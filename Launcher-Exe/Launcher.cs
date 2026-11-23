// IT Technician Toolkit - launcher (replaces START.bat / START-AsAdmin.bat).
// Finds Launcher\Toolkit.ps1 next to this exe (or in "Technical Support" / "IT-Toolkit")
// and starts it with Windows PowerShell exactly like START.bat does.
using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

internal static class Program
{
    [STAThread]
    private static int Main()
    {
        string baseDir = AppDomain.CurrentDomain.BaseDirectory;
        string[] roots =
        {
            baseDir,
            Path.Combine(baseDir, "Technical Support"),
            Path.Combine(baseDir, "IT-Toolkit")
        };

        string root = null;
        foreach (string r in roots)
        {
            if (File.Exists(Path.Combine(r, "Launcher", "Toolkit.ps1"))) { root = r; break; }
        }
        if (root == null)
        {
            MessageBox.Show(
                "Could not find Launcher\\Toolkit.ps1.\n\nKeep this program in the toolkit folder " +
                "(next to the Launcher folder), or next to the \"Technical Support\" / \"IT-Toolkit\" folder.",
                "IT Technician Toolkit", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }

        string script = Path.Combine(root, "Launcher", "Toolkit.ps1");
        string ps = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),
                                 "WindowsPowerShell", "v1.0", "powershell.exe");
        if (!File.Exists(ps)) ps = "powershell.exe";

        try
        {
            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = ps;
            psi.Arguments = "-NoProfile -ExecutionPolicy Bypass -STA -WindowStyle Hidden -File \"" + script + "\"";
            psi.WorkingDirectory = root;
            psi.UseShellExecute = false;   // inherits this process's elevation
            psi.CreateNoWindow = true;
            Process.Start(psi);
            return 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Could not start PowerShell:\n\n" + ex.Message,
                "IT Technician Toolkit", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }
    }
}
