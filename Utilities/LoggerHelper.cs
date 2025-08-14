using Serilog;

namespace AutomationFramework.Utilities
{
	public static class LoggerHelper
	{
		public static ILogger Logger { get; private set; }

		public static void InitLogger()
		{
			Logger = new LoggerConfiguration()
				.WriteTo.Console()
				.WriteTo.File("Logs/automation.log", rollingInterval: RollingInterval.Day)
				.CreateLogger();
		}
	}
}
