using OpenQA.Selenium;

namespace SauceDemo.Exam.De10.Pages;

/// <summary>
/// Page Object cho trang danh sách sản phẩm sau khi đăng nhập.
/// </summary>
public class InventoryPage : BasePage
{
    private static readonly By PageTitle = By.CssSelector("[data-test='title']");

    public InventoryPage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    /// <summary>
    /// Chờ tiêu đề trang xuất hiện rồi trả về nội dung, thay cho chờ cứng theo thời gian.
    /// </summary>
    public string GetTitle() => GetText(PageTitle);
}
