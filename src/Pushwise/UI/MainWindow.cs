using System.Collections.ObjectModel;
using Pushwise.Git;
using Pushwise.Rules;
using Terminal.Gui.App;
using Terminal.Gui.Input;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace Pushwise.UI;

public class MainWindow : Window
{
    private readonly IApplication _app;
    private readonly GitService _git;

    private readonly Label _header = new() { X = 0, Y = 0, Width = Dim.Fill() };
    private readonly Label _advice = new() { X = 0, Y = 2, Width = Dim.Fill(), Height = 4 };
    private readonly Label _filesTitle = new() { X = 0, Y = 6, Text = "Archivos  ([x] = preparado para el commit)" };
    private readonly ListView _list = new() { X = 0, Y = 7, Width = Dim.Fill(), Height = Dim.Fill(3) };
    private readonly Label _message = new() { X = 0, Y = Pos.AnchorEnd(3), Width = Dim.Fill() };
    private readonly TextField _commitInput = new() { X = 0, Y = Pos.AnchorEnd(2), Width = Dim.Fill(), Visible = false };
    private readonly Label _help = new()
    {
        X = 0,
        Y = Pos.AnchorEnd(1),
        Width = Dim.Fill(),
        Text = "[espacio] preparar  [c] commit  [f] fetch  [l] pull  [p] push  [i] arreglar .env  [r] refrescar  [q] salir"
    };

    private RepoStatus? _status;
    private List<(FileChange File, bool Staged)> _rows = new();

    public MainWindow(IApplication app, string repoPath)
    {
        _app = app;
        _git = new GitService(repoPath);

        Title = "Pushwise";
        Add(_header, _advice, _filesTitle, _list, _message, _commitInput, _help);

        _app.Keyboard.KeyDown += OnApplicationKeyDown;
        _commitInput.KeyDown += OnCommitKeyDown;

        Refresh();
    }

    // ---------- Dibujar el estado ----------

    private void Refresh()
    {
        var s = _git.GetStatus();
        _status = s;

        var branch = s.Branch ?? "(HEAD desacoplado)";
        _header.Text = s.HasUpstream
            ? $"Rama: {branch} → {s.Upstream}     ↓{s.Behind} atrás    ↑{s.Ahead} adelante"
            : $"Rama: {branch}     (sin rama remota)";

        _advice.Text = string.Join("\n",
            Advisor.Evaluate(s).Select(a => $"{Icon(a.Level)} {a.Message}"));

        // Un archivo puede aparecer dos veces: con cambios preparados y con cambios sin preparar.
        var previous = _list.Value ?? 0;
        _rows = s.Staged.Select(f => (File: f, Staged: true))
            .Concat(s.Unstaged.Select(f => (File: f, Staged: false)))
            .ToList();

        var lines = _rows.Select(r => Describe(r.File, r.Staged)).ToList();
        if (lines.Count == 0)
            lines.Add("(sin cambios)");

        _list.SetSource(new ObservableCollection<string>(lines));
        _list.Value = Math.Min(previous, lines.Count - 1);
    }

    private static string Icon(AdviceLevel level) => level switch
    {
        AdviceLevel.Warning => "⚠",
        AdviceLevel.Ok => "✓",
        _ => "•",
    };

    private static string Describe(FileChange f, bool staged)
    {
        var box = staged ? "[x]" : "[ ]";
        var state = f.IsConflicted ? "CONFLICTO"
            : f.IsUntracked ? "nuevo (sin seguimiento)"
            : StateWord(staged ? f.IndexStatus : f.WorkTreeStatus);
        return $"{box} {state,-24} {f.Path}";
    }

    private static string StateWord(char c) => c switch
    {
        'M' => "modificado",
        'A' => "agregado",
        'D' => "eliminado",
        'R' => "renombrado",
        'C' => "copiado",
        'T' => "tipo cambiado",
        _ => c.ToString(),
    };

    private static string FirstLine(string text) =>
        text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .FirstOrDefault() ?? "";

    private void Report(GitResult result, string okMessage)
    {
        _message.Text = result.Success
            ? okMessage
            : $"Error: {FirstLine(result.Error.Length > 0 ? result.Error : result.Output)}";
    }

    // ---------- Teclas ----------

    private void OnApplicationKeyDown(object? sender, Key key)
    {
        // Mientras escribes el mensaje del commit, las letras son para el campo de texto.
        if (_commitInput.Visible) return;

        if (key == Key.Space) ToggleStage();
        else if (key == Key.C) StartCommit();
        else if (key == Key.F) FetchRemote();
        else if (key == Key.L) Pull();
        else if (key == Key.P) Push();
        else if (key == Key.R) { Refresh(); _message.Text = "Actualizado."; }
        else if (key == Key.Q) _app.RequestStop();
        else if (key == Key.I) FixEnv();
        else return; // flechas y demás las maneja la lista

        key.Handled = true;
    }

    private void OnCommitKeyDown(object? sender, Key key)
    {
        if (key != Key.Enter) return;
        key.Handled = true;

        var text = _commitInput.Text.Trim();
        _commitInput.Visible = false;
        _list.SetFocus();

        if (text.Length == 0)
        {
            _message.Text = "Commit cancelado.";
            return;
        }

        Report(_git.Commit(text), $"Commit creado: {text}");
        Refresh();
    }

    // ---------- Acciones ----------

    private void ToggleStage()
    {
        var index = _list.Value ?? -1;
        if (index < 0 || index >= _rows.Count) return;

        var (file, staged) = _rows[index];
        var result = staged ? _git.Unstage(file.Path) : _git.Stage(file.Path);
        Report(result, staged
            ? $"Quitado de la preparación: {file.Path}"
            : $"Preparado: {file.Path}");
        Refresh();
    }

    private void StartCommit()
    {
        if (_status is null || !_status.Staged.Any())
        {
            _message.Text = "No hay nada preparado. Usa [espacio] sobre un archivo antes de hacer commit.";
            return;
        }

        _message.Text = "Mensaje del commit (Enter confirma, vacío cancela):";
        _commitInput.Text = "";
        _commitInput.Visible = true;
        _commitInput.SetFocus();
    }

    private void FetchRemote()
    {
        Report(_git.Fetch(), "Remoto consultado.");
        Refresh();
    }

    private void Pull()
    {
        Report(_git.Pull(), "Pull completado.");
        Refresh();
    }

    private void Push()
    {
        //esto evita que se haga push de un archivo sensible que no esté en .gitignore
        Refresh();
        if (_status!.EnvIssues.Count > 0)
        {
            _message.Text = $"Push bloqueado: {_status.EnvIssues[0].File} no es seguro de subir. Pulsa [i] para arreglarlo.";
            return;
        }
        // Sin un fetch previo, "atrás" puede estar desactualizado: Git solo sabe
        // lo que vio la última vez que consultó el remoto.
        var fetch = _git.Fetch();
        Refresh();
        if (!fetch.Success)
        {
            _message.Text = $"No pude consultar el remoto, así que no hago push. {FirstLine(fetch.Error)}";
            return;
        }

        var s = _status!;
        if (s.Behind > 0)
        {
            _message.Text = $"Push bloqueado: vas {s.Behind} commit(s) atrás del remoto. Haz pull [l] primero.";
            return;
        }

        if (s.HasUpstream && s.Ahead == 0)
        {
            _message.Text = "No hay commits nuevos para subir.";
            return;
        }

        Report(_git.Push(s), "Push completado.");
        Refresh();
    }

    private void FixEnv()
    {
        if (_status is null || _status.EnvIssues.Count == 0)
        {
            _message.Text = "No hay problemas con archivos .env.";
            return;
        }

        var issue = _status.EnvIssues[0];
        var result = _git.FixEnvIssue(issue);
        Report(result, issue.Problem == EnvProblem.Tracked
            ? $"{issue.File} ignorado y quitado del seguimiento. Haz commit para guardar el cambio."
            : $"{issue.File} agregado a .gitignore.");
        Refresh();
    }
}