using OpenQA.Selenium;

namespace SauceDemo.Exam.De10.Pages;

public class CheckoutPage : BasePage
{
    private static readonly By PageTitle = By.CssSelector("[data-test='title']");
    private static readonly By FirstName = By.Id("first-name");
    private static readonly By LastName = By.Id("last-name");
    private static readonly By PostalCode = By.Id("postal-code");
    private static readonly By ContinueButton = By.Id("continue");
    private static readonly By ItemName = By.CssSelector("[data-test='inventory-item-name']");
    private static readonly By FinishButton = By.Id("finish");
    private static readonly By CompletionHeader = By.CssSelector("[data-test='complete-header']");

    public CheckoutPage(IWebDriver driver, int timeoutSeconds) : base(driver, timeoutSeconds) { }

    public void EnterCustomerInformation(string firstName, string lastName, string postalCode)
    {
        WaitForText(PageTitle, "Checkout: Your Information");
        Type(FirstName, firstName);
        Type(LastName, lastName);
        Type(PostalCode, postalCode);
        Click(ContinueButton);
    }

    public string ReadOverviewItem()
    {
        WaitForText(PageTitle, "Checkout: Overview");
        return GetText(ItemName);
    }

    public void FinishOrder() => Click(FinishButton);

    public string WaitForConfirmation()
    {
        WaitForText(PageTitle, "Checkout: Complete!");
        return GetText(CompletionHeader);
    }
}
