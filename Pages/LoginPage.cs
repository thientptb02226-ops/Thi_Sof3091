using OpenQA.Selenium;

namespace SauceDemo.Exam.De10.Pages;

/// <summary>
/// Page Object cho trang đăng nhập SauceDemo. Locator được giữ riêng tư trong lớp này.
/// </summary>
public class LoginPage : BasePage
{
    private static readonly By UsernameInput = By.CssSelector("[data-test='username']");
    private static readonly By PasswordInput = By.CssSelector("[data-test='password']");
    private static readonly By LoginButton = By.CssSelector("[data-test='login-button']");
    private static readonly By ErrorBanner = By.CssSelector("[data-test='error']");

    public LoginPage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    public void Open(string baseUrl) => Driver.Navigate().GoToUrl(baseUrl);

    public void Login(string username, string password)
    {
        Type(UsernameInput, username);
        Type(PasswordInput, password);
        Click(LoginButton);
    }

    public string GetErrorMessage() => GetText(ErrorBanner);
}
