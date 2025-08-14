using System;

namespace AutomationFramework.Utilities
{
	public static class PowerShellHelper
	{
		public static string RunCommand(string script, bool runAsAdmin = false)
		{
			var psi = new System.Diagnostics.ProcessStartInfo()
			{
				FileName = "powershell.exe",
				Arguments = $"-Command \"{script}\"",
				RedirectStandardOutput = true,
				UseShellExecute = false,
				CreateNoWindow = true
			};
			if (runAsAdmin)
			{
				psi.Verb = "runas";
			}
			var process = System.Diagnostics.Process.Start(psi);
			string output = process.StandardOutput.ReadToEnd();
			process.WaitForExit();
			return output;
		}
	}
}
