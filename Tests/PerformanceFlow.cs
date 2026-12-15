using System.Diagnostics;
using NUnit.Framework;
using OpenQA.Selenium;
using SauceDemo.Exam.De10.Config;
using SauceDemo.Exam.De10.Pages;

namespace SauceDemo.Exam.De10.Tests;

internal static class PerformanceFlow
{
    private const string BackpackName = "Sauce Labs Backpack";

    internal static TimeSpan Execute(IWebDriver driver, TestSettings settings, PerformanceScenario scenario)
    {
        var login = new LoginPage(driver, settings.TimeoutSeconds);
        var inventory = new InventoryPage(driver, settings.TimeoutSeconds);
        login.Open(settings.BaseUrl);

        var stopwatch = Stopwatch.StartNew();
        login.Login(scenario.Username, scenario.Password);
        Assert.That(inventory.WaitForProducts(), Is.EqualTo("Products"));
        var loginElapsed = stopwatch.Elapsed;

        switch (scenario.Action)
        {
            case PerformanceAction.Login:
                break;
            case PerformanceAction.Sort:
                var originalPrices = inventory.ReadPrices();
                inventory.SortByPriceAscending();
                Assert.That(inventory.ReadPrices(), Is.EqualTo(originalPrices.Order()));
                break;
            case PerformanceAction.AddToCart:
            case PerformanceAction.Checkout:
                inventory.AddBackpackToCart();
                Assert.That(inventory.WaitForCartCount(1), Is.EqualTo("1"));
                inventory.OpenCart();
                var cart = new CartPage(driver, settings.TimeoutSeconds);
                Assert.That(cart.WaitForCart(), Is.EqualTo("Your Cart"));
                Assert.That(cart.ReadItemName(), Is.EqualTo(BackpackName));
                if (scenario.Action == PerformanceAction.Checkout)
                {
                    Checkout(driver, settings.TimeoutSeconds, cart);
                }
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(scenario), scenario.Action, "Hành động chưa hỗ trợ.");
        }

        stopwatch.Stop();
        var message = $"[TIME] {scenario.Username} | {scenario.Action} | " +
                      $"login={loginElapsed.TotalSeconds:F3}s | total={stopwatch.Elapsed.TotalSeconds:F3}s | " +
                      $"limit={scenario.MaxAllowedSeconds:F1}s";
        TestContext.Progress.WriteLine(message);
        TestContext.Out.WriteLine(message);
        return stopwatch.Elapsed;
    }

    internal static void AssertBudget(PerformanceScenario scenario, TimeSpan elapsed)
    {
        Assert.That(elapsed.TotalSeconds, Is.LessThanOrEqualTo(scenario.MaxAllowedSeconds),
            $"Vượt ngưỡng thời gian của {scenario.CaseName}.");
    }

    private static void Checkout(IWebDriver driver, int timeoutSeconds, CartPage cart)
    {
        var checkout = new CheckoutPage(driver, timeoutSeconds);
        cart.StartCheckout();
        checkout.EnterCustomerInformation("Sauce", "Tester", "700000");
        Assert.That(checkout.ReadOverviewItem(), Is.EqualTo(BackpackName));
        checkout.FinishOrder();
        Assert.That(checkout.WaitForConfirmation(), Is.EqualTo("Thank you for your order!"));
    }
}
