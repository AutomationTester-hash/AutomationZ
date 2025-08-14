# AutomationFramework

A robust, maintainable C# automation framework for Windows and Oracle VM automation with BDD, reporting, and logging.

## Features
- Windows UI automation (WinAppDriver)
- PowerShell command execution (admin/user)
- Oracle VirtualBox VM automation (direct and UI)
- BDD with SpecFlow (Gherkin)
- NUnit test runner
- Allure reporting
- Serilog logging
- Configurable via appsettings.json

## Structure
- Features: Gherkin feature files
- StepDefinitions: Step definition classes
- Helpers: PowerShell, VM, Config helpers
- Drivers: WinAppDriver setup/teardown
- Pages: Page Objects for UI automation
- Configs: Config files
- Reports: Test reports
- Logs: Automation logs

## Getting Started
1. Restore NuGet packages: `dotnet restore`
2. Build the solution: `dotnet build`
3. Set environment variable `VM_AUTOMATION_MODE` to `Direct` or `UI` as needed.
4. Add your features and step definitions.
5. Run tests: `dotnet test`
6. View reports in the Reports folder.

## Dependencies
- SpecFlow
- NUnit
- Allure.NUnit
- Serilog
- Microsoft.Extensions.Configuration

## Notes
- Update `Configs/appsettings.json` with your VM and WinAppDriver details.
- Extend with more helpers/pages as needed for your application.

dotnet test --logger "html;LogFilePath=TestResults/TestResult.html"
