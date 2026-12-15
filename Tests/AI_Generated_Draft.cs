using NUnit.Framework;

namespace SauceDemo.Exam.De10.Tests;

public partial class PerformanceWaitTests
{
    [Test]
    public void LoginSlowUser_WaitsForProductsTitle()
    {
        var scenario = PerformanceScenario.For("performance_glitch_user", PerformanceAction.Login);
        var elapsed = PerformanceFlow.Execute(Driver, Settings, scenario);
        PerformanceFlow.AssertBudget(scenario, elapsed);
    }
}
