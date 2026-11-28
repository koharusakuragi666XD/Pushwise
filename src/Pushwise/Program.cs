using Pushwise.Git;
using Pushwise.UI;
using Terminal.Gui.App;

var repoPath = Directory.GetCurrentDirectory();

if (!new GitService(repoPath).IsRepository())
{
    Console.WriteLine("Esta carpeta no es un repositorio de Git.");
    return 1;
}

using IApplication app = Application.Create();
app.Init("ansi");

using var window = new MainWindow(app, repoPath);
app.Run(window);
return 0;