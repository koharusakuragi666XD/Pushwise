using Pushwise.Diff;

namespace Pushwise.Git;

public record FileDiff(
    IReadOnlyList<DiffRow> Rows,
    string Description, // el comando usado + una breve explicacion
    int Added,
    int Removed);