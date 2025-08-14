using TechTalk.SpecFlow;
using NUnit.Framework;
using AutomationFramework.Utilities;
using System.Diagnostics;

namespace AutomationFramework.StepDefinitions
{
    [Binding]
    public class OracleVMSteps
    {
        [BeforeTestRun]
        public static void BeforeTestRun()
        {
            AutomationFramework.Utilities.LoggerHelper.InitLogger();
        }
        [Given("I open Oracle VirtualBox Manager")]
        public void GivenIOpenOracleVirtualBoxManager()
        {
            AutomationFramework.Utilities.LoggerHelper.Logger?.Information("Opening Oracle VirtualBox Manager");
            var vboxPath = AutomationFramework.Utilities.ConfigHelper.Get("VBoxManagePath");
            // Replace VBoxManage.exe with VirtualBox.exe for UI
            var vboxUIPath = vboxPath.Replace("VBoxManage.exe", "VirtualBox.exe");
            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = vboxUIPath,
                    UseShellExecute = true
                }
            };
            process.Start();
            System.Threading.Thread.Sleep(3000); // Wait 3 seconds so user can see the VM Manager UI
            var screenshotPath = AutomationFramework.Utilities.ScreenshotHelper.Capture("OpenVMManager");
            AutomationFramework.Utilities.LoggerHelper.Logger?.Information($"Screenshot saved: {screenshotPath}");
            Assert.That(!process.HasExited, Is.True, $"VirtualBox Manager did not start. Tried path: {vboxUIPath}");
        }
    [Given(@"I start the VM ""(.*)"" directly")]
        public void GivenIStartTheVMDirectly(string vmName)
        {
            // Always power off first to avoid duplicate/locked runs
            Utilities.VMHelper.EnsureVMStopped(vmName);
            var headless = Utilities.VMHelper.IsHeadless();
            var typeArg = headless ? "headless" : "gui";
            AutomationFramework.Utilities.LoggerHelper.Logger?.Information($"[OracleVMSteps] Headless config: {headless}, using typeArg: {typeArg}");
            var result = Utilities.VMHelper.RunVBoxManage($"startvm \"{vmName}\" --type {typeArg}");
            Utilities.LoggerHelper.Logger?.Information($"Start VM result: {result}");
            Assert.That(result.Contains("success") || result.Contains("already running"), Is.True);
        }

    [When(@"I start the VM ""(.*)"" using UI")]
        public void WhenIStartTheVMUsingUI(string vmName)
        {
            // Implement UI automation for starting the VM using WinAppDriver or similar
            var screenshotPath = AutomationFramework.Utilities.ScreenshotHelper.Capture($"StartVM_{vmName}");
            AutomationFramework.Utilities.LoggerHelper.Logger?.Information($"Screenshot saved: {screenshotPath}");
            Assert.Inconclusive("UI automation for starting the VM is not implemented.");
        }

        [Then(@"I should be able to run automation inside the VM")]
        public void ThenIShouldBeAbleToRunAutomationInsideTheVM()
        {
            var screenshotPath = AutomationFramework.Utilities.ScreenshotHelper.Capture("AutomationCheck");
            AutomationFramework.Utilities.LoggerHelper.Logger?.Information($"Screenshot saved: {screenshotPath}");
            // Implement your validation logic here
            Assert.Inconclusive("Validation for automation inside the VM is not implemented.");
        }
        [AfterScenario]
        public void AfterScenario()
        {
            // Power off the VM at the end of the scenario
            var vmName = AutomationFramework.Utilities.ConfigHelper.Get("VMName");
            if (!string.IsNullOrEmpty(vmName))
            {
                var result = AutomationFramework.Utilities.VMHelper.RunVBoxManage($"controlvm \"{vmName}\" poweroff");
                AutomationFramework.Utilities.LoggerHelper.Logger?.Information($"VM '{vmName}' powered off at scenario end. Result: {result}");
            }

            // Wait 5 seconds before closing VirtualBox Manager so user can view it
            System.Threading.Thread.Sleep(5000);

            // Close VirtualBox Manager UI if open
            try
            {
                foreach (var proc in System.Diagnostics.Process.GetProcessesByName("VirtualBox"))
                {
                    proc.Kill();
                    AutomationFramework.Utilities.LoggerHelper.Logger?.Information($"VirtualBox Manager process (PID: {proc.Id}) killed at scenario end.");
                }
            }
            catch (System.Exception ex)
            {
                AutomationFramework.Utilities.LoggerHelper.Logger?.Error($"Failed to close VirtualBox Manager: {ex.Message}");
            }
        }
    }
}
