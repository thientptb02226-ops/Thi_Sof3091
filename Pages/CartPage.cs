using OpenQA.Selenium;

namespace SauceDemo.Exam.De10.Pages;

public class CartPage : BasePage
{
    private static readonly By PageTitle = By.CssSelector("[data-test='title']");
    private static readonly By ItemName = By.CssSelector("[data-test='inventory-item-name']");
    private static readonly By CheckoutButton = By.Id("checkout");

    public CartPage(IWebDriver driver, int timeoutSeconds) : base(driver, timeoutSeconds) { }

    public string WaitForCart() => WaitForText(PageTitle, "Your Cart");
    public string ReadItemName() => GetText(ItemName);
    public void StartCheckout() => Click(CheckoutButton);
}
