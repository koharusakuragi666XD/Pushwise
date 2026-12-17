using System.Collections;
using System.Collections.Specialized;
using Pushwise.Diff;
using Terminal.Gui.Drawing;
using Terminal.Gui.Views;
// "Attribute" existe también en System: este alias evita la ambigüedad.
using TgAttribute = Terminal.Gui.Drawing.Attribute;

namespace Pushwise.UI;

public sealed class DiffListSource : IListDataSource
{
    private record Palette(TgAttribute Gutter, TgAttribute Text);

    private static readonly Color DimColor = new(120, 120, 120);

    private static readonly Palette AddedPalette = new(
        new TgAttribute(new Color(120, 190, 120), new Color(22, 54, 28)),
        new TgAttribute(new Color(190, 240, 190), new Color(28, 70, 36)));

    private static readonly Palette RemovedPalette = new(
        new TgAttribute(new Color(200, 130, 130), new Color(62, 24, 28)),
        new TgAttribute(new Color(255, 190, 190), new Color(78, 30, 36)));

    private static readonly TgAttribute HunkAttribute =
        new(new Color(210, 210, 210), new Color(56, 56, 56));

    private static readonly TgAttribute MatchAttribute =
        new(new Color(0, 0, 0), new Color(230, 190, 40));

    private readonly IReadOnlyList<DiffRow> _rows;
    private readonly List<SplitRow> _split;
    private readonly bool _isSplit;
    private readonly List<string> _texts;   // el texto de cada fila, para buscar
    private readonly int _numberWidth;

    public string? SearchTerm { get; set; }

    public DiffListSource(IReadOnlyList<DiffRow> rows, bool split)
    {
        _rows = rows;
        _isSplit = split;
        _split = split ? DiffParser.ToSplit(rows) : new List<SplitRow>();

        _texts = split
            ? _split.Select(r => string.Join(" ",
                    new[] { r.Full?.Text, r.Left?.Text, r.Right?.Text }.Where(t => t is not null))).ToList()
            : rows.Select(r => r.Text).ToList();

        var largest = rows.Select(r => Math.Max(r.OldNo ?? 0, r.NewNo ?? 0)).DefaultIfEmpty(0).Max();
        _numberWidth = Math.Max(3, largest.ToString().Length);
    }

    public List<int> FindMatches(string term)
    {
        var matches = new List<int>();
        for (var i = 0; i < _texts.Count; i++)
            if (_texts[i].Contains(term, StringComparison.OrdinalIgnoreCase))
                matches.Add(i);
        return matches;
    }

    // ---------- Miembros de IListDataSource ----------

    public int Count => _isSplit ? _split.Count : _rows.Count;
    public int MaxItemLength => 0;
    public bool SuspendCollectionChangedEvent { get; set; }
    public event NotifyCollectionChangedEventHandler? CollectionChanged { add { } remove { } }

    public bool IsMarked(int item) => false;
    public void SetMark(int item, bool value) { }
    public void RenderMark(ListView container, int item, int row, bool isMarked, bool allowMultiple) { }
    public IList ToList() => _texts;
    public void Dispose() { }

    public void Render(ListView container, bool selected, int item, int col, int line, int width, int start = 0)
    {
        if (item < 0 || item >= Count || width <= 0) return;

        container.Move(col, line);

        if (_isSplit) RenderSplit(container, selected, _split[item], width);
        else RenderUnified(container, selected, _rows[item], width);

        // Sin esto, el área vacía bajo la lista se pinta con el último color usado.
        container.SetAttribute(NormalOf(container));
    }
    // ---------- Dibujo ----------

    private void RenderUnified(ListView view, bool selected, DiffRow row, int width)
    {
        if (row.Kind is DiffRowKind.Hunk or DiffRowKind.Note)
        {
            DrawFull(view, selected, row, width);
            return;
        }

        var number = row.Kind == DiffRowKind.Removed ? row.OldNo : row.NewNo;
        DrawCell(view, selected, row.Kind, number, row.Text, width);
    }

    private void RenderSplit(ListView view, bool selected, SplitRow row, int width)
    {
        if (row.Full is { } full)
        {
            DrawFull(view, selected, full, width);
            return;
        }

        var leftWidth = (width - 1) / 2;
        var rightWidth = width - 1 - leftWidth;

        DrawSide(view, selected, row.Left, isLeft: true, leftWidth);

        if (!selected) view.SetAttribute(new TgAttribute(DimColor, NormalOf(view).Background));
        view.AddStr("│");

        DrawSide(view, selected, row.Right, isLeft: false, rightWidth);
    }

    private void DrawSide(ListView view, bool selected, DiffRow? row, bool isLeft, int width)
    {
        if (width <= 0) return;

        if (row is null)
        {
            if (!selected) view.SetAttribute(NormalOf(view));
            view.AddStr(new string(' ', width));
            return;
        }

        DrawCell(view, selected, row.Kind, isLeft ? row.OldNo : row.NewNo, row.Text, width);
    }

    // Cabeceras @@ y notas: ocupan toda la fila.
    private static void DrawFull(ListView view, bool selected, DiffRow row, int width)
    {
        if (!selected)
        {
            view.SetAttribute(row.Kind == DiffRowKind.Hunk
                ? HunkAttribute
                : new TgAttribute(DimColor, NormalOf(view).Background));
        }

        view.AddStr(Fit(" " + row.Text, width));
    }

    // Una celda: número de línea + marcador (+ / -) + texto, rellenada hasta cubrir su ancho.
    private void DrawCell(ListView view, bool selected, DiffRowKind kind, int? number, string text, int width)
    {
        var marker = kind switch
        {
            DiffRowKind.Added => '+',
            DiffRowKind.Removed => '-',
            _ => ' ',
        };

        var gutter = $"{(number?.ToString() ?? "").PadLeft(_numberWidth)} {marker} ";
        var palette = PaletteFor(view, kind);

        if (!selected) view.SetAttribute(palette.Gutter);

        var room = width - gutter.Length;
        if (room <= 0)
        {
            view.AddStr(Fit(gutter, width));   // ni siquiera cabe la cabecera: la recortamos
            return;
        }

        view.AddStr(gutter);                   // solo la cabecera; el texto va a continuación

        var body = Fit(text, room);

        // En la fila seleccionada se usa el color de selección de la librería, sin resaltar.
        if (selected || string.IsNullOrEmpty(SearchTerm))
        {
            if (!selected) view.SetAttribute(palette.Text);
            view.AddStr(body);
            return;
        }

        DrawHighlighted(view, body, palette.Text);
    }

    private void DrawHighlighted(ListView view, string text, TgAttribute normal)
    {
        var term = SearchTerm!;
        var pos = 0;

        while (pos < text.Length)
        {
            var hit = text.IndexOf(term, pos, StringComparison.OrdinalIgnoreCase);
            if (hit < 0) hit = text.Length; // no quedan coincidencias

            if (hit > pos)
            {
                view.SetAttribute(normal);
                view.AddStr(text[pos..hit]);
            }

            if (hit >= text.Length) break;

            view.SetAttribute(MatchAttribute);
            view.AddStr(text.Substring(hit, term.Length));
            pos = hit + term.Length;
        }
    }

    private static Palette PaletteFor(ListView view, DiffRowKind kind)
    {
        if (kind == DiffRowKind.Added) return AddedPalette;
        if (kind == DiffRowKind.Removed) return RemovedPalette;

        var normal = NormalOf(view);
        return new Palette(new TgAttribute(DimColor, normal.Background), normal);
    }

    private static TgAttribute NormalOf(ListView view) => view.GetAttributeForRole(VisualRole.Normal);

    // Exactamente "width" caracteres: recorta o rellena con espacios, así el color cubre toda la fila.
    private static string Fit(string text, int width) =>
        width <= 0 ? "" : text.Length >= width ? text[..width] : text.PadRight(width);
}