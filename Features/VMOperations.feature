Feature: VM Operations
  Scenario: Start VM and run PowerShell command
    Given the VM "DemoVM" is running
    When I run "Get-Process" in PowerShell as admin
    Then the output should contain "explorer"
