namespace Pushwise.Git;

using System.Text;
using Pushwise.Diff;

public class GitService
{
    private readonly GitRunner _git;
    private readonly string _root;

    public GitService(string repoPath)
    {
        // Trabajamos siempre desde la raíz del repo: git status da rutas relativas a ella.
        var root = new GitRunner(repoPath).Run("rev-parse", "--show-toplevel").Output.Trim();
        _root = root.Length > 0 ? root : repoPath;
        _git = new GitRunner(_root);
    }
    public bool IsRepository() =>
        _git.Run("rev-parse", "--is-inside-work-tree").Success;

    private bool HasCommits() =>
        _git.Run("rev-parse", "--verify", "HEAD").Success;

    public RepoStatus GetStatus()
    {
        // porcelain=v2 es un formato pensado para que los programas lo lean.
        // -z separa las entradas con caracteres nulos, así los nombres con espacios no dan problemas.
        var result = _git.Run("status", "--porcelain=v2", "--branch", "-z");

        string? branch = null;
        string? upstream = null;
        int ahead = 0, behind = 0;
        var files = new List<FileChange>();

        var tokens = result.Output.Split('\0', StringSplitOptions.RemoveEmptyEntries);
        for (var i = 0; i < tokens.Length; i++)
        {
            var line = tokens[i];

            if (line.StartsWith("# branch.head "))
            {
                var name = line["# branch.head ".Length..];
                branch = name == "(detached)" ? null : name;
            }
            else if (line.StartsWith("# branch.upstream "))
            {
                upstream = line["# branch.upstream ".Length..];
            }
            else if (line.StartsWith("# branch.ab "))
            {
                var parts = line.Split(' ');          // "# branch.ab +2 -1"
                ahead = Math.Abs(int.Parse(parts[2]));
                behind = Math.Abs(int.Parse(parts[3]));
            }
            else if (line.StartsWith("1 "))           // cambio normal
            {
                var p = line.Split(' ', 9);
                files.Add(new FileChange(p[8], p[1][0], p[1][1]));
            }
            else if (line.StartsWith("2 "))           // renombrado o copiado
            {
                var p = line.Split(' ', 10);
                files.Add(new FileChange(p[9], p[1][0], p[1][1]));
                i++; // con -z, la ruta original viene en el siguiente elemento: la saltamos
            }
            else if (line.StartsWith("u "))           // conflicto
            {
                var p = line.Split(' ', 11);
                files.Add(new FileChange(p[10], p[1][0], p[1][1], IsConflicted: true));
            }
            else if (line.StartsWith("? "))           // archivo nuevo sin seguimiento
            {
                files.Add(new FileChange(line[2..], '.', '?', IsUntracked: true));
            }
        }

        return new RepoStatus(branch, upstream, ahead, behind, files, FindEnvIssues());
    }

    // git add -- <archivo>
    public GitResult Stage(string path) => _git.Run("add", "--", path);

    // Sacar un archivo del staging. En un repo sin commits, "restore" no funciona.
    public GitResult Unstage(string path) =>
        HasCommits()
            ? _git.Run("restore", "--staged", "--", path)
            : _git.Run("rm", "--cached", "--", path);

    public GitResult Commit(string message) => _git.Run("commit", "-m", message);

    public GitResult Fetch() => _git.Run("fetch");

    // --ff-only: solo avanza si no hay que mezclar historias. Si divergieron, falla
    // en lugar de crear un merge sorpresa.
    public GitResult Pull() => _git.Run("pull", "--ff-only");

    private static string[] PushArgs(RepoStatus status, string branch) =>
    status.HasUpstream
        ? ["push"]
        : ["push", "--set-upstream", "origin", branch];

    // El comando que se ejecutaría, para mostrarlo ANTES de confirmar.
    public string DescribePush(RepoStatus status) =>
        status.Branch is null
            ? "git push"
            : "git " + string.Join(' ', PushArgs(status, status.Branch));

    public GitResult Push(RepoStatus status)
    {
        if (status.Branch is null)
            return new GitResult(1, "", "Estás en HEAD desacoplado: cambia a una rama antes de hacer push.");

        return _git.Run(PushArgs(status, status.Branch));
    }

    private string? GetRoot()
    {
        var root = _git.Run("rev-parse", "--show-toplevel").Output.Trim();
        return root.Length == 0 ? null : root;
    }

    // .env, .env.local, .env.production... pero no los de ejemplo, que sí se suben a propósito.
    public static bool IsEnvFileName(string name) =>
        (name == ".env" || name.StartsWith(".env."))
        && !name.EndsWith(".example")
        && !name.EndsWith(".sample")
        && !name.EndsWith(".template");

    public IReadOnlyList<EnvIssue> FindEnvIssues()
    {
        var root = GetRoot();
        if (root is null) return [];

        var rootGit = new GitRunner(root);
        var issues = new List<EnvIssue>();

        foreach (var path in Directory.EnumerateFiles(root))
        {
            var name = Path.GetFileName(path);
            if (!IsEnvFileName(name)) continue;

            // ¿Git ya lo sigue? (exit 0 = sí)
            if (rootGit.Run("ls-files", "--error-unmatch", "--", name).Success)
            {
                issues.Add(new EnvIssue(name, EnvProblem.Tracked));
                continue;
            }

            // ¿Está ignorado? (exit 0 = sí, 1 = no)
            if (!rootGit.Run("check-ignore", "-q", "--", name).Success)
                issues.Add(new EnvIssue(name, EnvProblem.NotIgnored));
        }

        return issues;
    }

    public GitResult FixEnvIssue(EnvIssue issue)
    {
        var root = GetRoot();
        if (root is null)
            return new GitResult(1, "", "No pude encontrar la raíz del repositorio.");

        try
        {
            var gitignore = Path.Combine(root, ".gitignore");
            var existing = File.Exists(gitignore) ? File.ReadAllText(gitignore) : "";

            var alreadyListed = existing.Split('\n').Any(l => l.Trim() == issue.File);
            if (!alreadyListed)
            {
                var prefix = existing.Length > 0 && !existing.EndsWith('\n') ? "\n" : "";
                File.AppendAllText(gitignore, prefix + issue.File + "\n");
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return new GitResult(1, "", $"No pude escribir .gitignore: {e.Message}");
        }

        // Si ya estaba en seguimiento, hay que dejar de seguirlo.
        var gitignoreCommand = $"echo {issue.File} >> .gitignore";
        if (issue.Problem != EnvProblem.Tracked)
            return new GitResult(0, "", "", gitignoreCommand);

        // --cached NO borra el archivo de tu disco: solo deja de seguirlo.
        var removal = new GitRunner(root).Run("rm", "--cached", "--", issue.File);
        return removal with { Command = $"{gitignoreCommand}  &&  {removal.Command}" };
    }
    private const int MaxDiffRows = 3000;

    public FileDiff GetDiff(FileChange file, bool staged)
    {
        if (file.IsUntracked)
            return PreviewNewFile(file.Path);

        var args = new List<string> { "diff", "--no-color", "--no-ext-diff" };
        if (staged) args.Add("--cached");
        args.Add("--");
        args.Add(file.Path);

        var description = staged
            ? $"Comando: git diff --cached -- {file.Path}   (compara lo preparado con el último commit)"
            : $"Comando: git diff -- {file.Path}   (compara tu carpeta con lo preparado)";

        var result = _git.Run(args.ToArray());
        if (!result.Success)
            return Message($"Error de Git: {result.Error.Trim()}", description);

        var rows = DiffParser.Parse(result.Output);
        if (rows.Count == 0)
            return Message("(no hay diferencias de contenido que mostrar)", description);

        return new FileDiff(
            Limit(rows),
            description,
            rows.Count(r => r.Kind == DiffRowKind.Added),
            rows.Count(r => r.Kind == DiffRowKind.Removed));
    }

    private FileDiff PreviewNewFile(string path)
    {
        const string description = "Archivo nuevo: Git aún no lo conoce, así que se muestra su contenido completo.";
        var full = Path.Combine(_root, path);

        if (path.EndsWith('/') || Directory.Exists(full))
            return Message("(carpeta nueva: Git todavía no conoce sus archivos. Prepárala con [espacio] y los verás uno por uno)", description);

        try
        {
            if (new FileInfo(full).Length > 1_000_000)
                return Message("(archivo demasiado grande para mostrarlo aquí)", description);

            var bytes = File.ReadAllBytes(full);
            if (bytes.Length == 0)
                return Message("(archivo vacío)", description);
            if (bytes.Take(8000).Contains((byte)0))
                return Message("(archivo binario: no se puede mostrar como texto)", description);

            var text = Encoding.UTF8.GetString(bytes);
            var lines = text.Split('\n').Select(DiffParser.Clean).ToList();
            if (text.EndsWith('\n')) lines.RemoveAt(lines.Count - 1);

            var rows = lines
                .Select((line, i) => new DiffRow(DiffRowKind.Added, null, i + 1, line))
                .ToList();

            return new FileDiff(Limit(rows), description, rows.Count, 0);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return Message($"No pude leer el archivo: {e.Message}", description);
        }
    }

    private static FileDiff Message(string text, string description) =>
        new([new DiffRow(DiffRowKind.Note, null, null, text)], description, 0, 0);

    private static IReadOnlyList<DiffRow> Limit(List<DiffRow> rows)
    {
        if (rows.Count <= MaxDiffRows) return rows;

        var shown = rows.Take(MaxDiffRows).ToList();
        shown.Add(new DiffRow(DiffRowKind.Note, null, null,
            $"... ({rows.Count - MaxDiffRows} líneas más no se muestran)"));
        return shown;
    }
}