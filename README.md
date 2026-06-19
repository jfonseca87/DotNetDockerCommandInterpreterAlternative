# DotNetDockerCommandInterpreterAlternative

A solution containing three .NET projects that together provide a Windows-native alternative workflow for running Docker commands via **WSL (Windows Subsystem for Linux)**. Instead of relying on Docker Desktop, these tools translate Windows paths and commands into WSL-compatible Docker commands.

### Projects

1. **DotNetDockerCommandInterpreterAlternative** - A .NET 8 console application that translates Windows-style `docker build` commands (with Windows paths like `C:\projects\...`) into equivalent WSL commands using `/mnt/` paths, then executes them via `wsl -d Ubuntu`.

2. **DotNetDockerComposeInterpreter** - A .NET 8 console application that does the same translation for `docker-compose` commands, converting Windows paths to WSL paths and prepending `docker` automatically.

3. **DotNetDockerServiceRunner** - A .NET 8 Windows Forms application that lives in the system tray. It manages a WSL Ubuntu instance for Docker: automatically starts it on launch and shuts it down on exit, providing a lightweight Docker background service without Docker Desktop.

## Technologies

- .NET 8 / .NET 8 Windows Forms
- C#
- WSL (Windows Subsystem for Linux)
- System Tray NotifyIcon (WinForms)

## Features

- Windows-to-WSL path translation for Docker commands
- Automatic `docker build` / `docker-compose` command rewriting
- System tray service for managing WSL Docker instances
- Lightweight alternative to Docker Desktop

## How to Run

```bash
# CLI interpreters
dotnet run --project DotNetDockerCommandInterpreterAlternative
dotnet run --project DotNetDockerComposeInterpreter

# Windows Forms system tray app
dotnet run --project DotNetDockerServiceRunner
```
