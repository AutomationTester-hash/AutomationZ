Feature: Oracle VM Automation
  Scenario: Open Oracle VM in UI and check if VM is opened
    Given I open Oracle VirtualBox Manager
    When I start the VM "DemoVM" using UI
    Then I should be able to run automation inside the VM
