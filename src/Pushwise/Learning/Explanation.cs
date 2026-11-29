namespace Pushwise.Learning;

public record HelpEntry(string Heading, string[] Lines);

public static class Explanations
{
    public static readonly IReadOnlyList<HelpEntry> Actions =
    [
        new("[espacio]  Preparar o quitar de la preparación",
        [
            "Comando:  git add -- <archivo>   o   git restore --staged -- <archivo>",
            "Qué hace: elige qué cambios entrarán en el próximo commit.",
            "          Preparar no guarda nada todavía: solo marca el archivo.",
            "Riesgo:   ninguno. No borra ni modifica tu trabajo.",
        ]),
        new("[c]  Commit",
        [
            "Comando:  git commit -m \"mensaje\"",
            "Qué hace: guarda en el historial una foto de lo que está preparado.",
            "          Es local: nadie más lo ve hasta que hagas push.",
            "Cuándo:   al terminar una unidad de trabajo con sentido.",
            "Riesgo:   bajo. Se puede corregir mientras no lo hayas publicado.",
        ]),
        new("[f]  Fetch (consultar el remoto)",
        [
            "Comando:  git fetch",
            "Qué hace: descarga información del remoto sin tocar tus archivos.",
            "          Sirve para saber si hay cambios nuevos (↓ atrás).",
            "Riesgo:   ninguno.",
        ]),
        new("[l]  Pull (traer cambios)",
        [
            "Comando:  git pull --ff-only",
            "Qué hace: trae los commits del remoto y los suma a tu rama.",
            "          Solo avanza si no hay que mezclar historias: si tu rama y",
            "          el remoto divergieron, se detiene en vez de crear un merge.",
            "Cuándo:   cuando vas atrás del remoto (↓), antes de hacer push.",
            "Riesgo:   bajo. Si tienes cambios sin guardar que chocan, Git se niega.",
        ]),
        new("[p]  Push (publicar)",
        [
            "Comando:  git push   (primera vez: git push --set-upstream origin <rama>)",
            "Qué hace: envía tus commits al remoto para que otros los vean.",
            "          Pushwise consulta el remoto antes y te pide confirmación.",
            "Cuándo:   con commits terminados y al día con el remoto.",
            "Riesgo:   medio. Publicar es difícil de deshacer: si subes una clave,",
            "          hay que darla por comprometida y cambiarla.",
        ]),
        new("[i]  Arreglar un archivo .env inseguro",
        [
            "Comando:  añade el archivo a .gitignore y, si ya estaba en seguimiento,",
            "          git rm --cached -- <archivo>",
            "Qué hace: Git deja de seguir el archivo. NO se borra de tu disco.",
            "          Después hay que hacer commit para guardar el cambio.",
            "Riesgo:   bajo. Si ya lo publicaste, cambia esas claves igualmente.",
        ]),
        new("[r]  Refrescar",
        [
            "Comando:  git status",
            "Qué hace: vuelve a leer el estado del repositorio.",
            "Riesgo:   ninguno.",
        ]),
    ];

    public static readonly IReadOnlyList<HelpEntry> Glossary =
    [
        new("[x]  Preparado (staged)",
        [
            "Git marcó este cambio para el próximo commit.",
            "Si haces commit ahora, entrará en el historial.",
        ]),
        new("[ ]  Sin preparar",
        [
            "El cambio existe en tu carpeta, pero no entrará en el commit.",
            "Usa [espacio] para prepararlo.",
        ]),
        new("nuevo (sin seguimiento)",
        [
            "Git todavía no conoce este archivo. No es parte del proyecto",
            "hasta que lo prepares y hagas commit.",
        ]),
        new("modificado / eliminado",
        [
            "El archivo ya estaba en Git y cambió (o fue borrado).",
        ]),
        new("CONFLICTO",
        [
            "Dos cambios chocaron y Git no sabe cuál conservar.",
            "Hay que resolverlo a mano antes de continuar.",
        ]),
        new("↑ adelante   ↓ atrás",
        [
            "↑ son commits tuyos que el remoto no tiene (falta hacer push).",
            "↓ son commits del remoto que tú no tienes (falta hacer pull).",
        ]),
    ];

    // La ayuda como líneas sueltas, para mostrarlas en la lista (que se puede desplazar).
    public static IEnumerable<string> HelpLines()
    {
        yield return "ACCIONES";
        yield return "";
        foreach (var entry in Actions) foreach (var line in Format(entry)) yield return line;

        yield return "QUÉ SIGNIFICA LO QUE VES";
        yield return "";
        foreach (var entry in Glossary) foreach (var line in Format(entry)) yield return line;
    }

    private static IEnumerable<string> Format(HelpEntry entry)
    {
        yield return entry.Heading;
        foreach (var line in entry.Lines) yield return "     " + line;
        yield return "";
    }
}