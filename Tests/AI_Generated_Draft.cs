using NUnit.Framework;
using OpenQA.Selenium;
using SauceDemo.Exam.De10.Pages;

namespace SauceDemo.Exam.De10.Tests;

// [AI GENERATED DRAFT - CẦN THẨM ĐỊNH & BẮT LỖI AI (Y7)]
public class AI_Generated_PerformanceDraft
{
    public void HandleSlowLogin_AIDraft(IWebDriver driver)
    {
        // AI lỗi 1: Bịa tên tài khoản "slow_user" (thực tế: "performance_glitch_user")
        var loginPage = new LoginPage(driver);
        loginPage.Login("slow_user", "secret_sauce");

        // AI lỗi 2: Đề xuất tăng Thread.Sleep(10000) để tránh timeout!
        Thread.Sleep(10000);
        // AI lỗi 3: Trộn ImplicitWait cục bộ mà không dùng WebDriverWait
        driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(15);
        Assert.That(driver.Url, Does.Contain("inventory"));
    }
}
