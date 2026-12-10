using System.Diagnostics;

namespace CameraControlDemo
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.SetDefaultFont(new Font("Segoe UI", 10F));

            Application.SetColorMode(SystemColorMode.Dark);

#region New in .NET 11
            Application.SetDefaultFormRevealMode(FormRevealMode.Classic);
            Application.SetDefaultVisualStylesMode(VisualStylesMode.Classic);
#endregion

            using TextWriterTraceListener? diagnostics = CreateDiagnosticListener();
            if (diagnostics is not null)
            {
                Trace.Listeners.Add(diagnostics);
                Trace.AutoFlush = true;
            }

            try
            {
                Application.Run(new MainForm());
            }
            finally
            {
                if (diagnostics is not null)
                {
                    Trace.Listeners.Remove(diagnostics);
                }
            }
        }

        private static TextWriterTraceListener? CreateDiagnosticListener()
        {
            try
            {
                string directory = Path.GetDirectoryName(CameraSettings.FilePath)!;
                Directory.CreateDirectory(directory);
                return new TextWriterTraceListener(new StreamWriter(new FileStream(
                    Path.Combine(directory, "camera-errors.log"), FileMode.Append,
                    FileAccess.Write, FileShare.ReadWrite)));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show($"Camera diagnostics could not be opened: {ex.Message}",
                    "Camera Control Demo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
        }
    }
}