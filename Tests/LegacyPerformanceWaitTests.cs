using NUnit.Framework;
using SauceDemo.Exam.De10.Pages;

namespace SauceDemo.Exam.De10.Tests;

public class PerformanceWaitTests : BaseTest
{
    [Test]
    public void LoginSlowUser_WaitsForProductsTitle()
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);
        loginPage.Open(Settings.BaseUrl);
        loginPage.Login("performance_glitch_user", "secret_sauce");

        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds);
        Assert.That(inventoryPage.GetTitle(), Is.EqualTo("Products"));
    }
}
