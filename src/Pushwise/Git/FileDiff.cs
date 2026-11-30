namespace Pushwise.Git;

public record FileDiff(
    IReadOnlyList<string> Lines, //Esto se muestra en pantalla
    string Description, //comando usado + breve explicacion
    int Added,
    int Removed);