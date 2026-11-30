namespace Pushwise.Git;

public enum EnvProblem { Tracked, NotIgnored }

public record EnvIssue(string File, EnvProblem Problem);

// estados de git: "." = sin cambios, "M" = modificado, "A" = agregado, "D" = eliminado".
public record FileChange
(
    string Path,
    char IndexStatus, // estado en la zona de preparación (staging area)
    char WorkTreeStatus, // estado en el directorio de trabajo
    bool IsUntracked = false,
    bool IsConflicted = false)
{
    public bool IsStaged => !IsUntracked && !IsConflicted && IndexStatus != '.';
    public bool HasUnstagedChanges => IsUntracked || IsConflicted || WorkTreeStatus != '.';
}
public record RepoStatus
(
    string? Branch,   // null si esta en HEAD desacoplado
    string? Upstream,   // la rama remota que sigue; null si no tiene
    int Ahead,      // commits locales que no se han subido
    int Behind,     // commits remotos que no se han bajado
    IReadOnlyList<FileChange> Files,
    IReadOnlyList<EnvIssue> EnvIssues)
{
    public bool HasUpstream => Upstream is not null;
    public IEnumerable<FileChange> Staged => Files.Where(f => f.IsStaged);
    public IEnumerable<FileChange> Unstaged => Files.Where(f => f.HasUnstagedChanges);
}