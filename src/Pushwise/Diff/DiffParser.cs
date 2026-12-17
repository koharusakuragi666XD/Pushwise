namespace Pushwise.Diff;

public static class DiffParser
{
    public static List<DiffRow> Parse(string output)
    {
        var rows = new List<DiffRow>();
        int oldNo = 0, newNo = 0;
        var inHunk = false;

        var lines = output.Split('\n').Select(Clean).ToList();
        if (lines.Count > 0 && lines[^1].Length == 0) lines.RemoveAt(lines.Count - 1);

        foreach (var line in lines)
        {
            if (line.StartsWith("@@"))
            {
                inHunk = true;
                (oldNo, newNo) = ReadHunkStart(line);
                rows.Add(new DiffRow(DiffRowKind.Hunk, null, null, line));
            }
            else if (!inHunk)
            {
                continue; // cabeceras técnicas (diff --git, index, ---, +++)
            }
            else if (line.StartsWith('+'))
            {
                rows.Add(new DiffRow(DiffRowKind.Added, null, newNo++, line[1..]));
            }
            else if (line.StartsWith('-'))
            {
                rows.Add(new DiffRow(DiffRowKind.Removed, oldNo++, null, line[1..]));
            }
            else if (line.StartsWith('\\'))
            {
                rows.Add(new DiffRow(DiffRowKind.Note, null, null, line)); // "\ No newline at end of file"
            }
            else
            {
                rows.Add(new DiffRow(DiffRowKind.Context, oldNo++, newNo++, line.Length > 0 ? line[1..] : ""));
            }
        }

        return rows;
    }

    // Empareja las líneas eliminadas con las agregadas para mostrarlas lado a lado.
    public static List<SplitRow> ToSplit(IReadOnlyList<DiffRow> rows)
    {
        var result = new List<SplitRow>();
        var removed = new List<DiffRow>();
        var added = new List<DiffRow>();

        void Flush()
        {
            var count = Math.Max(removed.Count, added.Count);
            for (var i = 0; i < count; i++)
                result.Add(new SplitRow(
                    i < removed.Count ? removed[i] : null,
                    i < added.Count ? added[i] : null,
                    null));
            removed.Clear();
            added.Clear();
        }

        foreach (var row in rows)
        {
            switch (row.Kind)
            {
                case DiffRowKind.Removed:
                    if (added.Count > 0) Flush(); // un '-' después de un '+' es otro bloque
                    removed.Add(row);
                    break;
                case DiffRowKind.Added:
                    added.Add(row);
                    break;
                case DiffRowKind.Context:
                    Flush();
                    result.Add(new SplitRow(row, row, null));
                    break;
                default: // Hunk y Note ocupan todo el ancho
                    Flush();
                    result.Add(new SplitRow(null, null, row));
                    break;
            }
        }

        Flush();
        return result;
    }

    // "@@ -10,6 +12,8 @@ ..." -> (10, 12)
    private static (int Old, int New) ReadHunkStart(string header)
    {
        var parts = header.Split(' ');
        return parts.Length >= 3 ? (Number(parts[1]), Number(parts[2])) : (0, 0);
    }

    private static int Number(string range) =>
        int.TryParse(range.TrimStart('-', '+').Split(',')[0], out var n) ? n : 0;

    // Quita retornos de carro (archivos de Windows) y cambia tabuladores, que descuadran la pantalla.
    public static string Clean(string line) => line.TrimEnd('\r').Replace("\t", "    ");
}