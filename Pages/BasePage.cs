using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SauceDemo.Exam.De10.Pages;

public abstract class BasePage
{
    protected IWebDriver Driver { get; }
    private readonly WebDriverWait _wait;

    protected BasePage(IWebDriver driver, int timeoutSeconds)
    {
        Driver = driver;
        _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
        _wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
    }

    protected void Click(By locator) => WaitForElement(locator, clickable: true).Click();

    protected void Type(By locator, string text)
    {
        var element = WaitForElement(locator, clickable: true);
        element.Clear();
        element.SendKeys(text);
    }

    protected string GetText(By locator) => WaitForElement(locator).Text;

    protected IWebElement WaitVisible(By locator) => WaitForElement(locator);

    protected string WaitForText(By locator, string expected)
    {
        return _wait.Until(driver =>
        {
            var element = driver.FindElement(locator);
            var text = element.Displayed ? element.Text : null;
            return text == expected ? text : null;
        })!;
    }

    protected IReadOnlyList<string> WaitForTexts(By locator, int minimumCount)
    {
        return _wait.Until(driver =>
        {
            var elements = driver.FindElements(locator);
            return elements.Count >= minimumCount && elements.All(element => element.Displayed)
                ? elements.Select(element => element.Text).ToArray()
                : null;
        })!;
    }

    private IWebElement WaitForElement(By locator, bool clickable = false)
    {
        return _wait.Until(driver =>
        {
            var element = driver.FindElement(locator);
            return element.Displayed && (!clickable || element.Enabled) ? element : null;
        })!;
    }
}
