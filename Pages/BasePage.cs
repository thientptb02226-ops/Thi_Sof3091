using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SauceDemo.Exam.De10.Pages;

/// <summary>
/// Chứa các thao tác Selenium dùng chung cho Page Object và luôn chờ phần tử sẵn sàng.
/// </summary>
public abstract class BasePage
{
    protected IWebDriver Driver { get; }
    private readonly WebDriverWait _wait;

    protected BasePage(IWebDriver driver, int timeoutSeconds = 10)
    {
        Driver = driver ?? throw new ArgumentNullException(nameof(driver));
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
    }

    protected IWebElement WaitVisible(By locator)
    {
        return _wait.Until(driver =>
        {
            try
            {
                var element = driver.FindElement(locator);
                return element.Displayed ? element : null;
            }
            catch (NoSuchElementException)
            {
                return null;
            }
            catch (StaleElementReferenceException)
            {
                return null;
            }
        })!;
    }

    protected IWebElement WaitClickable(By locator)
    {
        return _wait.Until(driver =>
        {
            try
            {
                var element = driver.FindElement(locator);
                return element.Displayed && element.Enabled ? element : null;
            }
            catch (NoSuchElementException)
            {
                return null;
            }
            catch (StaleElementReferenceException)
            {
                return null;
            }
        })!;
    }

    protected void Click(By locator) => WaitClickable(locator).Click();

    protected void Type(By locator, string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        var element = WaitClickable(locator);
        element.Clear();
        element.SendKeys(text);
    }

    protected string GetText(By locator) => WaitVisible(locator).Text;
}
