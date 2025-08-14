using System;
using System.Diagnostics;
using System.IO;
using Microsoft.Extensions.Configuration;

namespace AutomationFramework.Utilities
{
	public static class VMHelper
	{
		private static IConfigurationRoot config = new ConfigurationBuilder()
			.SetBasePath(Directory.GetCurrentDirectory())
			.AddJsonFile("Configs/appsettings.json")
			.Build();

		public static string RunVBoxManage(string args)
		{
			string vboxPath = config["VBoxManagePath"];
			AutomationFramework.Utilities.LoggerHelper.Logger?.Information($"Running VBoxManage: {vboxPath} {args}");
			var process = new Process
			{
				StartInfo = new ProcessStartInfo
				{
					FileName = vboxPath,
					Arguments = args,
					RedirectStandardOutput = true,
					UseShellExecute = false,
					CreateNoWindow = true
				}
			};
			process.Start();
			string output = process.StandardOutput.ReadToEnd();
			process.WaitForExit();
			AutomationFramework.Utilities.LoggerHelper.Logger?.Information($"VBoxManage output: {output}");
			return output;
		}

		public static void EnsureVMStopped(string vmName)
		{
			// Try to power off the VM if it's running
			string result = RunVBoxManage($"controlvm \"{vmName}\" poweroff");
			AutomationFramework.Utilities.LoggerHelper.Logger?.Information($"Power off VM result: {result}");
		}

		public static string GetAutomationMode()
		{
			return config["VM_AUTOMATION_MODE"];
		}

		public static bool IsHeadless()
		{
			bool.TryParse(config["Headless"], out var headless);
			return headless;
		}
	}
}
