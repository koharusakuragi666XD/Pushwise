namespace Pushwise.Git;

public class GitService
{
    private readonly GitRunner _git;

    public GitService(string repoPath)
    {
        _git = new GitRunner(repoPath);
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

        return new RepoStatus(branch, upstream, ahead, behind, files);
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

    public GitResult Push(RepoStatus status)
    {
        if (status.Branch is null)
            return new GitResult(1, "", "Estás en HEAD desacoplado: cambia a una rama antes de hacer push.");

        // Primera vez que se sube una rama: hay que decirle a dónde.
        return status.HasUpstream
            ? _git.Run("push")
            : _git.Run("push", "--set-upstream", "origin", status.Branch);
    }
}