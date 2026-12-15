using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SauceDemo.Exam.De10.Config;

namespace SauceDemo.Exam.De10.Tests;

public abstract class BaseTest
{
    protected IWebDriver Driver { get; private set; } = null!;
    protected TestSettings Settings { get; private set; } = null!;

    [SetUp]
    public void BaseSetUp()
    {
        Settings = TestSettings.Load();
        Log($"[START] {TestContext.CurrentContext.Test.Name} | {Settings.Browser} | Headless={Settings.Headless}");
        Driver = CreateBrowser();
    }

    [TearDown]
    public void BaseTearDown()
    {
        var outcome = TestContext.CurrentContext.Result.Outcome.Status;
        Log($"[END] {TestContext.CurrentContext.Test.Name} | Status={outcome}");

        try
        {
            if (outcome == TestStatus.Failed && Driver is ITakesScreenshot screenshotDriver)
            {
                CaptureFailure(screenshotDriver);
            }
        }
        finally
        {
            Driver?.Dispose();
            Driver = null!;
        }
    }

    protected void RestartBrowser()
    {
        Driver.Dispose();
        Driver = null!;
        Driver = CreateBrowser();
    }

    private IWebDriver CreateBrowser()
    {
        var options = new ChromeOptions
        {
            PageLoadStrategy = PageLoadStrategy.Eager
        };

        if (Settings.Headless)
        {
            options.AddArgument("--headless=new");
        }

        options.AddArgument($"--window-size={Settings.WindowSize}");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");
        options.AddUserProfilePreference("credentials_enable_service", false);
        options.AddUserProfilePreference("profile.password_manager_enabled", false);
        options.AddUserProfilePreference("profile.password_manager_leak_detection", false);

        return new ChromeDriver(options);
    }

    private static void Log(string message)
    {
        TestContext.Progress.WriteLine(message);
        TestContext.Out.WriteLine(message);
    }

    private static void CaptureFailure(ITakesScreenshot driver)
    {
        try
        {
            var testName = new string(TestContext.CurrentContext.Test.Name
                .Select(character => char.IsLetterOrDigit(character) ? character : '_')
                .Take(100)
                .ToArray());
            var fileName = $"{testName}_{DateTime.UtcNow:yyyyMMdd_HHmmss_fff}_{Guid.NewGuid():N}.png";
            var directory = GetScreenshotDirectory();
            Directory.CreateDirectory(directory);

            var path = Path.Combine(directory, fileName);
            driver.GetScreenshot().SaveAsFile(path);
            TestContext.AddTestAttachment(path, "Ảnh chụp khi kiểm thử thất bại");
            Log($"[SCREENSHOT] {path}");
        }
        catch (Exception exception)
        {
            Log($"[SCREENSHOT ERROR] {exception.Message}");
        }
    }

    private static string GetScreenshotDirectory()
    {
        var configuredPath = Environment.GetEnvironmentVariable("SCREENSHOT_DIR");
        if (!string.IsNullOrWhiteSpace(configuredPath))
        {
            return Path.GetFullPath(configuredPath);
        }

        for (var folder = new DirectoryInfo(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
        {
            if (File.Exists(Path.Combine(folder.FullName, "SauceDemo.Exam.De10.csproj")))
            {
                return Path.Combine(folder.FullName, "screenshots");
            }
        }

        return Path.Combine(TestContext.CurrentContext.WorkDirectory, "screenshots");
    }
}
