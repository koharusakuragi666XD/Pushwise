using System.ComponentModel;
using System.Diagnostics;

namespace Pushwise.Git;

public record GitResult(int ExitCode, string Output, string Error)
{
    public bool Success => ExitCode == 0;
}

public class GitRunner
{
    private readonly string _workingDirectory;

    public GitRunner(string workingDirectory)
    {
        _workingDirectory = workingDirectory;
    }

    public GitResult Run(params string[] args)
    {
        var startInfo = new ProcessStartInfo("git")
        {
            WorkingDirectory = _workingDirectory,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };

        //Argumentos uno por uno, asi no hay problemas con espacios ni comillas
        foreach (var arg in args)
            startInfo.ArgumentList.Add(arg);

        //si git pide credenciales, congelaria la UI, asi que deshabilitamos el prompt de git
        startInfo.Environment["GIT_TERMINAL_PROMPT"] = "0";

        try
        {
            using var process = Process.Start(startInfo)!;
            process.StandardInput.Close(); // git nunca debe esperar que escribamos algo

            // Leer salida y errores a la vez evita bloqueos si alguno se llena.
            var output = process.StandardOutput.ReadToEndAsync();
            var error = process.StandardError.ReadToEndAsync();
            process.WaitForExit();

            return new GitResult(process.ExitCode, output.Result, error.Result);
        }
        catch (Win32Exception)
        {
            return new GitResult(-1, "", "No se encontró 'git'. ¿Está instalado y en el PATH?");
        }
    }
}