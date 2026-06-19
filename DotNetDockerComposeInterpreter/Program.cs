using System.Diagnostics;

namespace DotNetDockerComposeInterpreter;

internal class Program
{
    static void Main(string[] args)
    {
        string commandLine = Environment.CommandLine;
        if (string.IsNullOrEmpty(commandLine))
        {
            Console.WriteLine("No command was passed!!!");
            return;
        }

        string command = commandLine[(commandLine.IndexOf(' ') + 1)..];

        if (command.Contains(" -f "))
        {
            string[] commandSplitted = command.Split(' ');
            string currentDirectory = Directory.GetCurrentDirectory();
            string[] curntDir = currentDirectory.Split('\\');
            string unit = curntDir[0].Replace(':', ' ').Trim().ToLower();
            string currentDirectoryFormatted = $"{unit}/{string.Join('/', curntDir.Skip(1))}";
            command = $"{commandSplitted[0]} -f /mnt/{currentDirectoryFormatted}/docker-compose.yml {string.Join(" ", commandSplitted.Skip(1))} ";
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
