using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace AutomationFramework.Utilities
{
    public static class WindowHelper
    {
        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        public static void BringProcessToFront(string processName)
        {
            try
            {
                foreach (var proc in Process.GetProcessesByName(processName))
                {
                    if (proc.MainWindowHandle != IntPtr.Zero)
                    {
                        SetForegroundWindow(proc.MainWindowHandle);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggerHelper.Logger?.Error($"Failed to bring {processName} to front: {ex.Message}");
            }
        }
    }
}
