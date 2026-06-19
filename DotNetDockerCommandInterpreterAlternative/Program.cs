using System.Diagnostics;
using System.Text.RegularExpressions;

namespace DotNetDockerCommandInterpreterAlternative;

internal class Program
{
    static void Main(string[] args)
    {
        // string commandLine = Environment.CommandLine;
        string commandLine = "C:\\Users\\jorfonse1\\source\\repos\\DotNetDockerCommandInterpreterAlternative\\DotNetDockerCommandInterpreterAlternative\\bin\\Debug\\net8.0\\DotNetDockerCommandInterpreterAlternative.dll build -f C:\\projects\\projectone\\docker\\Dockerfile .";

        Console.WriteLine("original-command {0}", commandLine);

        if (string.IsNullOrEmpty(commandLine))
        {
            Console.WriteLine("No command was passed!!!");
            return;
        }

        string command = commandLine[(commandLine.IndexOf(' ') + 1)..];
        string pattern = @"^(?:[a-zA-Z]:)?(?:\\[^\\/:*?""<>|\r\n]+)+\\?$";

        if (command.Contains("build") && command.Contains(" -f "))
        {
            List<string> commandSplitted = [.. command.Split(' ')];
            int pathIndex = commandSplitted.IndexOf("-f");
            string path = commandSplitted[pathIndex + 1];
            string[] curntDir = path.Split('\\');
            string unit = curntDir[0].Replace(':', ' ').Trim().ToLower();
            string currentDirectoryFormatted = $"{unit}/{string.Join('/', curntDir.Skip(1))}";

            List<int> pathIndexes = new List<int> { 0, pathIndex, pathIndex + 1 };
            foreach (var item in pathIndexes)
            {
                commandSplitted.RemoveAt(item);
            }

            command = $"docker {commandSplitted[0]} -f /mnt/{currentDirectoryFormatted}/Dockerfile {string.Join(" ", commandSplitted)} ";
        }
        else if (command.Contains("build"))
        {
            string[] commandSplitted = command.Split(' ');
            string currentDirectory = Directory.GetCurrentDirectory();
            string[] curntDir = currentDirectory.Split('\\');
            string unit = curntDir[0].Replace(':', ' ').Trim().ToLower();
            string currentDirectoryFormatted = $"{unit}/{string.Join('/', curntDir.Skip(1))}";
            command = $"docker {commandSplitted[0]} -f /mnt/{currentDirectoryFormatted}/Dockerfile {string.Join(" ", commandSplitted)} ";
        }
        else
        {
            command = $"docker {command}";
        }

        Console.WriteLine(command);

        try
        {
            // Exec wsl linux docker command
            // RunDockerCommandInWSL(command);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error ocurred ", ex.Message);
            throw;
        }
    }

    static void RunDockerCommandInWSL(string command)
    {
        string dockerDistribution = "Ubuntu";
        ProcessStartInfo psi = new ProcessStartInfo
        {
            FileName = "wsl",
            Arguments = $"-d {dockerDistribution} {command}",
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        Process process = new Process
        {
            StartInfo = psi
        };

        process.Start();
        string output = process.StandardOutput.ReadToEnd();
        Console.WriteLine(output);
        process.WaitForExit();
    }

}
