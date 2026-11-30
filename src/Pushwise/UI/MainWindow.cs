using System.Collections.ObjectModel;
using Pushwise.Git;
using Pushwise.Rules;
using Pushwise.Learning;
using Terminal.Gui.App;
using Terminal.Gui.Input;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace Pushwise.UI;

public class MainWindow : Window
{
    private readonly IApplication _app;
    private readonly GitService _git;
    private const string FilesTitleText = "Archivos  ([x] = preparado para el commit)";

    private readonly Label _header = new() { X = 0, Y = 0, Width = Dim.Fill() };
    private readonly Label _advice = new() { X = 0, Y = 2, Width = Dim.Fill(), Height = 4 };
    private readonly Label _filesTitle = new() { X = 0, Y = 6, Text = FilesTitleText };
    private readonly ListView _list = new() { X = 0, Y = 7, Width = Dim.Fill(), Height = Dim.Fill(4) };
    private readonly Label _message = new() { X = 0, Y = Pos.AnchorEnd(3), Width = Dim.Fill() };
    private readonly TextField _commitInput = new() { X = 0, Y = Pos.AnchorEnd(2), Width = Dim.Fill(), Visible = false };
    private readonly Label _commandLine = new() { X = 0, Y = Pos.AnchorEnd(4), Width = Dim.Fill() };
    private readonly Label _help = new()
    {
        X = 0,
        Y = Pos.AnchorEnd(1),
        Width = Dim.Fill(),
        Text = "[espacio] preparar  [c] commit  [d] cambios  [f] fetch  [l] pull  [p] push  [i] .env  [h] ayuda  [r] refrescar  [q] salir"
    };

    private RepoStatus? _status;
    private List<(FileChange File, bool Staged)> _rows = new();

    private Action? _pendingAction;   // acción que espera un "sí" o un "no"
    private bool _helpMode;
    private bool _diffMode;
    private int _savedIndex;   // para recordar qué archivo estabas mirando al volver

    public MainWindow(IApplication app, string repoPath)
    {
        _app = app;
        _git = new GitService(repoPath);

        Title = "Pushwise";
        Add(_header, _advice, _filesTitle, _list, _commandLine, _message, _commitInput, _help);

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
        ShowCommand("Comando ejecutado", result.Command);
    }

    private void ShowCommand(string prefix, string command) =>
        _commandLine.Text = string.IsNullOrEmpty(command) ? "" : $"{prefix}: {command}";

    // Deja la pregunta en pantalla y espera [s] o [n].
    private void Confirm(string question, Action onYes)
    {
        _pendingAction = onYes;
        _message.Text = $"{question}   [s] sí   [n] no";
    }

    // ---------- Teclas ----------

    private void OnApplicationKeyDown(object? sender, Key key)
    {
        // Mientras escribes el mensaje del commit, las letras son para el campo de texto.
        if (_commitInput.Visible) return;

        // Con una confirmación pendiente, solo cuentan [s] y [n].
        if (_pendingAction is not null)
        {
            if (key == Key.S)
            {
                var onYes = _pendingAction;
                _pendingAction = null;
                onYes();
            }
            else if (key == Key.N)
            {
                _pendingAction = null;
                _message.Text = "Cancelado. No se hizo ningún cambio.";
                _commandLine.Text = "";
            }
            else return;

            key.Handled = true;
            return;
        }

        // En la ayuda solo se puede volver con [h] o salir; las flechas desplazan la lista.
        if (_helpMode)
        {
            if (key == Key.H) ToggleHelp();
            else if (key == Key.Q) _app.RequestStop();
            else return;

            key.Handled = true;
            return;
        }
        // En la vista de cambios solo se puede volver con [d] o salir; las flechas desplazan la lista.
        if (_diffMode)
        {
            if (key == Key.D) LeaveDiff();
            else if (key == Key.Q) _app.RequestStop();
            else return;

            key.Handled = true;
            return;
        }

        Action? action = null;
        if (key == Key.Space) action = ToggleStage;
        else if (key == Key.C) action = StartCommit;
        else if (key == Key.F) action = FetchRemote;
        else if (key == Key.L) action = Pull;
        else if (key == Key.P) action = Push;
        else if (key == Key.I) action = FixEnv;
        else if (key == Key.H) action = ToggleHelp;
        else if (key == Key.R) action = () => { Refresh(); _message.Text = "Actualizado."; };
        else if (key == Key.Q) action = () => _app.RequestStop();
        else if (key == Key.D) action = ShowDiff;

        if (action is null) return; // flechas y demás las maneja la lista

        _commandLine.Text = ""; // que no quede un comando viejo junto a un mensaje nuevo
        action();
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

        // Confirmación 1: preparar un archivo que suele tener claves.
        if (!staged && GitService.IsEnvFileName(Path.GetFileName(file.Path)))
        {
            ShowCommand("Se ejecutaría", $"git add -- {file.Path}");
            Confirm($"⚠ {file.Path} suele contener claves o contraseñas. Mejor ignóralo con [i]. ¿Prepararlo igual?",
                () => ApplyToggle(file, staged));
            return;
        }

        ApplyToggle(file, staged);
    }

    private void ApplyToggle(FileChange file, bool staged)
    {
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
        Refresh();
        if (_status!.EnvIssues.Count > 0)
        {
            _message.Text = $"Push bloqueado: {_status.EnvIssues[0].File} no es seguro de subir. Pulsa [i] para arreglarlo.";
            return;
        }

        // Sin un fetch previo, "atrás" puede estar desactualizado.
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

        // Confirmación 2: publicar es lo más difícil de deshacer.
        var summary = s.HasUpstream
            ? $"Vas a enviar {s.Ahead} commit(s) a {s.Upstream}"
            : $"Vas a publicar la rama '{s.Branch}' en 'origin' por primera vez";

        ShowCommand("Se ejecutará", _git.DescribePush(s));
        Confirm($"{summary}. Otras personas podrán verlos. ¿Continuar?", () =>
        {
            Report(_git.Push(s), "Push completado.");
            Refresh();
        });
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

    private void ToggleHelp()
    {
        _helpMode = !_helpMode;

        if (_helpMode)
        {
            _savedIndex = _list.Value ?? 0;
            _filesTitle.Text = "Ayuda: ¿qué hace cada acción?   (flechas para desplazarte, [h] para volver)";
            _list.SetSource(new ObservableCollection<string>(Explanations.HelpLines().ToList()));
            _list.Value = 0;
        }
        else
        {
            _filesTitle.Text = FilesTitleText;
            Refresh();
            _list.Value = Math.Min(_savedIndex, Math.Max(_rows.Count - 1, 0));
        }
    }
    // Permite ver los cambios de un archivo línea por línea, con + y - y la ubicación en el archivo.
    private void ShowDiff()
    {
        var index = _list.Value ?? -1;
        if (index < 0 || index >= _rows.Count)
        {
            _message.Text = "Selecciona un archivo de la lista para ver sus cambios.";
            return;
        }

        var (file, staged) = _rows[index];
        var diff = _git.GetDiff(file, staged);

        _savedIndex = index;
        _diffMode = true;

        var where = staged ? "lo que entrará en el commit" : "aún sin preparar";
        _filesTitle.Text = $"Cambios en {file.Path}  (+{diff.Added} −{diff.Removed})  [{where}]  [d] volver";
        _commandLine.Text = diff.Description;
        _message.Text = "+ línea agregada    - línea eliminada    @@ ubicación en el archivo";

        _list.SetSource(new ObservableCollection<string>(diff.Lines.ToList()));
        _list.Value = 0;
    }
    // Deja la lista de cambios y vuelve a la lista de archivos.
    private void LeaveDiff()
    {
        _diffMode = false;
        _filesTitle.Text = FilesTitleText;
        _commandLine.Text = "";
        _message.Text = "";

        Refresh();
        _list.Value = Math.Min(_savedIndex, Math.Max(_rows.Count - 1, 0));
    }
}