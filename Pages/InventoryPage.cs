using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SauceDemo.Exam.De10.Pages;

public class InventoryPage : BasePage
{
    private static readonly By PageTitle = By.CssSelector("[data-test='title']");
    private static readonly By SortMenu = By.CssSelector("[data-test='product-sort-container']");
    private static readonly By ProductPrice = By.CssSelector("[data-test='inventory-item-price']");
    private static readonly By AddBackpack = By.Id("add-to-cart-sauce-labs-backpack");
    private static readonly By CartLink = By.CssSelector("[data-test='shopping-cart-link']");
    private static readonly By CartBadge = By.CssSelector("[data-test='shopping-cart-badge']");

    public InventoryPage(IWebDriver driver, int timeoutSeconds) : base(driver, timeoutSeconds) { }

    public string WaitForProducts() => WaitForText(PageTitle, "Products");

    public void SortByPriceAscending() => new SelectElement(WaitVisible(SortMenu)).SelectByValue("lohi");

    public IReadOnlyList<decimal> ReadPrices() =>
        WaitForTexts(ProductPrice, minimumCount: 2)
            .Select(price => decimal.Parse(price.TrimStart('$'), System.Globalization.CultureInfo.InvariantCulture))
            .ToArray();

    public void AddBackpackToCart() => Click(AddBackpack);
    public string WaitForCartCount(int count) => WaitForText(CartBadge, count.ToString());
    public void OpenCart() => Click(CartLink);

}
