using Pushwise.Git;

namespace Pushwise.Rules;

public enum AdviceLevel { Ok, Info, Warning }

public record Advice(AdviceLevel Level, string Message);

public static class Advisor
{
    public static IReadOnlyList<Advice> Evaluate(RepoStatus s)
    {
        var advice = new List<Advice>();

        foreach (var issue in s.EnvIssues)
        {
            advice.Add(issue.Problem == EnvProblem.Tracked
                ? new(AdviceLevel.Warning,
                    $"¡{issue.File} ya está en el seguimiento de Git! Ignorarlo después no lo quita. Pulsa [i] para arreglarlo. Si ya lo subiste a un remoto, cambia esas claves.")
                : new(AdviceLevel.Warning,
                    $"{issue.File} no está en .gitignore y podría subirse por error. Pulsa [i] para ignorarlo."));
        }

        if (s.Files.Any(f => f.IsConflicted))
            advice.Add(new(AdviceLevel.Warning,
                "Hay archivos en conflicto. Resuélvelos antes de seguir."));

        if (s.HasUpstream)
        {
            if (s.Behind > 0 && s.Ahead > 0)
                advice.Add(new(AdviceLevel.Warning,
                    $"Tu rama y el remoto divergieron (↑{s.Ahead} ↓{s.Behind}). Necesitas integrar los cambios; por ahora hazlo desde la terminal."));
            else if (s.Behind > 0)
                advice.Add(new(AdviceLevel.Warning,
                    $"Tu rama va {s.Behind} commit(s) atrás del remoto. Haz pull [l] antes de hacer push."));
            else if (s.Ahead > 0)
                advice.Add(new(AdviceLevel.Info,
                    $"Tienes {s.Ahead} commit(s) sin subir. Puedes hacer push [p]."));
        }
        else if (s.Branch is not null)
        {
            advice.Add(new(AdviceLevel.Info,
                "Esta rama aún no está en el remoto. Tu primer push la publicará."));
        }

        var staged = s.Staged.Count();
        if (staged > 0)
            advice.Add(new(AdviceLevel.Info,
                $"Tienes {staged} archivo(s) preparados. Haz commit [c] para guardarlos en el historial."));

        if (s.Unstaged.Any())
            advice.Add(new(AdviceLevel.Info,
                "Hay cambios sin preparar. Selecciona un archivo y pulsa [espacio] para incluirlo en el próximo commit."));

        if (advice.Count == 0)
            advice.Add(new(AdviceLevel.Ok, "Todo al día: nada pendiente."));

        return advice;
    }
}