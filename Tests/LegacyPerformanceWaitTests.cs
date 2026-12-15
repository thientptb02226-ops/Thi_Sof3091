using NUnit.Framework;

namespace SauceDemo.Exam.De10.Tests;

[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public partial class PerformanceWaitTests : BaseTest
{
    [Test]
    public void CompareCheckoutTimes_ForStandardAndGlitchUsers()
    {
        var standard = PerformanceScenario.For("standard_user", PerformanceAction.Checkout);
        var glitch = PerformanceScenario.For("performance_glitch_user", PerformanceAction.Checkout);

        var standardElapsed = PerformanceFlow.Execute(Driver, Settings, standard);
        RestartBrowser();
        var glitchElapsed = PerformanceFlow.Execute(Driver, Settings, glitch);

        TestContext.Out.WriteLine(
            $"[COMPARE] standard_user={standardElapsed.TotalSeconds:F3}s | " +
            $"performance_glitch_user={glitchElapsed.TotalSeconds:F3}s | " +
            $"glitch - standard={(glitchElapsed - standardElapsed).TotalSeconds:+0.000;-0.000;0.000}s");

        Assert.Multiple(() =>
        {
            PerformanceFlow.AssertBudget(standard, standardElapsed);
            PerformanceFlow.AssertBudget(glitch, glitchElapsed);
        });
    }
}
