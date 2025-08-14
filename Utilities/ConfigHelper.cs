using Microsoft.Extensions.Configuration;
using System.IO;

namespace AutomationFramework.Utilities
{
	public static class ConfigHelper
	{
		private static IConfigurationRoot config = new ConfigurationBuilder()
			.SetBasePath(Directory.GetCurrentDirectory())
			.AddJsonFile("Configs/appsettings.json")
			.Build();

		public static string Get(string key)
		{
			return config[key];
		}
	}
}
