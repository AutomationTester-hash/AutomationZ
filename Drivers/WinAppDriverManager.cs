using System.Diagnostics;

namespace AutomationFramework.Drivers
{
    public static class WinAppDriverManager
    {
        private static Process _winAppDriverProcess;

        public static void StartWinAppDriver(string url = "http://127.0.0.1:4723")
        {
            if (_winAppDriverProcess == null || _winAppDriverProcess.HasExited)
            {
                _winAppDriverProcess = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "WinAppDriver.exe",
                        Arguments = url.Replace("http://", ""),
                        UseShellExecute = false,
                        CreateNoWindow = true
                    }
                };
                _winAppDriverProcess.Start();
            }
        }

        public static void StopWinAppDriver()
        {
            if (_winAppDriverProcess != null && !_winAppDriverProcess.HasExited)
            {
                _winAppDriverProcess.Kill();
                _winAppDriverProcess = null;
            }
        }
    }
}
