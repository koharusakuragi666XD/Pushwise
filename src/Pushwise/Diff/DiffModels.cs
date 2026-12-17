namespace Pushwise.Diff;

public enum DiffRowKind { Hunk, Context, Added, Removed, Note }

// una línea del diff ya interpretada
public record DiffRow(DiffRowKind Kind, int? OldNo, int? NewNo, string Text);

// una fila de la vista de dos columnas: o una cabecera que ocupa todo el ancho
// o un par izquierda / derecha (cualquiera de las dos puede faltar)
public record SplitRow(DiffRow? Left, DiffRow? Right, DiffRow? Full);