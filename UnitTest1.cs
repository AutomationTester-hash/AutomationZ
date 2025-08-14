using AutomationFramework.Utilities;

namespace AutomationFramework;

public class Tests
{
    [SetUp]
    public void Setup()
    {
        LoggerHelper.InitLogger();
    }

    [Test]
    public void Test1()
    {
        LoggerHelper.Logger?.Information("Sample test started");
        Assert.Pass();
    }
}
