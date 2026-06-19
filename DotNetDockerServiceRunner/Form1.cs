using System.Diagnostics;

namespace DotNetDockerServiceRunner;

public partial class Form1 : Form
{
    private NotifyIcon notifyIcon;
    private ContextMenuStrip contextMenuStrip;

    public Form1()
    {
        InitializeComponent();
        InitializeNotifyIcon();
    }

    private async void Form1_Load(object sender, EventArgs e)
    {
        this.ShowInTaskbar = false;
        this.WindowState = FormWindowState.Minimized;
        this.Hide();

        await InitializeDockerLinux();
    }

    private async void ExitMenuItem_Click(object sender, EventArgs e)
    {
        // Cerrar la aplicación cuando se hace clic en "Salir"
        await StopDockerLinux();
        Application.Exit();
    }

    private void InitializeNotifyIcon()
    {
        notifyIcon = new NotifyIcon();
        notifyIcon.Icon = new Icon("Icons/icon.ico"); // Reemplaza "icon.ico" con la ubicación de tu icono
        notifyIcon.Visible = true;
        notifyIcon.Text = "Custom Docker - Initializing";

        contextMenuStrip = new ContextMenuStrip();
        ToolStripMenuItem exitMenuItem = new ToolStripMenuItem("Quit");
        exitMenuItem.Click += ExitMenuItem_Click!;
        contextMenuStrip.Items.Add(exitMenuItem);

        notifyIcon.ContextMenuStrip = contextMenuStrip;
    }

    private Task InitializeDockerLinux()
    {
        return Task.Run(() => 
        {
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = "wsl",
                Arguments = $"-d Ubuntu",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using Process process = Process.Start(psi)!;
            notifyIcon.Text = "Custom Docker - Running";
            process.WaitForExit();
        });
    }

    private static async Task StopDockerLinux()
    {
        await Task.Run(() =>
        {
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = "wsl",
                Arguments = $"--shutdown",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using Process process = Process.Start(psi)!;
            process.WaitForExit();
            process.Kill();
        });
            
    }
}
