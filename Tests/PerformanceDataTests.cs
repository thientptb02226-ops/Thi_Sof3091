using NUnit.Framework;

namespace SauceDemo.Exam.De10.Tests;

[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class PerformanceDataTests : BaseTest
{
    [TestCaseSource(typeof(PerformanceScenario), nameof(PerformanceScenario.All))]
    public void RunsScenarioWithinBudget(PerformanceScenario scenario)
    {
        var elapsed = PerformanceFlow.Execute(Driver, Settings, scenario);
        PerformanceFlow.AssertBudget(scenario, elapsed);
    }
}
