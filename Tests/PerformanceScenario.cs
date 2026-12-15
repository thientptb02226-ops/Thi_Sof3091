using System.Text.Json;
using NUnit.Framework;

namespace SauceDemo.Exam.De10.Tests;

public enum PerformanceAction
{
    Login,
    Sort,
    AddToCart,
    Checkout
}

public sealed record PerformanceScenario(
    string CaseName,
    string Username,
    string Password,
    PerformanceAction Action,
    double MaxAllowedSeconds)
{
    private static readonly IReadOnlyList<PerformanceScenario> Scenarios = Load();

    public static IEnumerable<TestCaseData> All()
    {
        return Scenarios.Select(scenario => new TestCaseData(scenario).SetName(scenario.CaseName));
    }

    public static PerformanceScenario For(string username, PerformanceAction action) =>
        Scenarios.Single(scenario => scenario.Username == username && scenario.Action == action);

    private static IReadOnlyList<PerformanceScenario> Load()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "TestData", "performance_users.json");
        var options = new JsonSerializerOptions
        {
            Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter(allowIntegerValues: false) }
        };

        var scenarios = JsonSerializer.Deserialize<PerformanceScenario[]>(File.ReadAllText(path), options);
        if (scenarios is null || scenarios.Length == 0 ||
            scenarios.Any(scenario => string.IsNullOrWhiteSpace(scenario.CaseName) ||
                                      string.IsNullOrWhiteSpace(scenario.Username) ||
                                      string.IsNullOrEmpty(scenario.Password) ||
                                      !double.IsFinite(scenario.MaxAllowedSeconds) ||
                                      scenario.MaxAllowedSeconds <= 0) ||
            scenarios.Select(scenario => scenario.CaseName).Distinct().Count() != scenarios.Length)
        {
            throw new InvalidDataException($"Kịch bản kiểm thử không hợp lệ: {path}");
        }

        return scenarios;
    }
}
