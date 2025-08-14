using TechTalk.SpecFlow;
using AutomationFramework.Utilities;
using NUnit.Framework;

namespace AutomationFramework.StepDefinitions
{
    [Binding]
    public class VMOperationsSteps
    {
        private string _psOutput;

    [Given("the VM \"(.*)\" is running")]
    public void GivenTheVMIsRunning(string vmName)
    {
        var mode = VMHelper.GetAutomationMode();
        if (mode == "Direct")
        {
            // Always power off first to avoid duplicate/locked runs
            VMHelper.EnsureVMStopped(vmName);
            var headless = VMHelper.IsHeadless();
            var typeArg = headless ? "headless" : "gui";
            AutomationFramework.Utilities.LoggerHelper.Logger?.Information($"[VMOperationsSteps] Headless config: {headless}, using typeArg: {typeArg}");
            var result = VMHelper.RunVBoxManage($"startvm \"{vmName}\" --type {typeArg}");
            AutomationFramework.Utilities.LoggerHelper.Logger?.Information($"Start VM result: {result}");
            Assert.That(result.Contains("success") || result.Contains("already running"), Is.True);
        }
        else
        {
            // UI automation for VirtualBox Manager (to be implemented with WinAppDriver)
            // ...existing code...
        }
    }

    [When("I run \"(.*)\" in PowerShell as admin")]
    public void WhenIRunInPowerShellAsAdmin(string command)
        {
            _psOutput = PowerShellHelper.RunCommand(command, true);
        }

    [Then("the output should contain \"(.*)\"")]
    public void ThenTheOutputShouldContain(string expected)
        {
            Assert.That(_psOutput.Contains(expected), Is.True);
        }
    }
}
