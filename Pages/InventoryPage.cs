using OpenQA.Selenium;

namespace SauceDemo.Exam.De08.Pages;

/// <summary>
/// Page Object cho trang Danh sách sản phẩm (/inventory.html).
/// </summary>
public class InventoryPage : BasePage
{
    private readonly By _pageTitle = By.CssSelector("[data-test='title']");
    private readonly By _inventoryContainer = By.CssSelector("[data-test='inventory-container']");

    public SidebarMenu Menu { get; }

    public InventoryPage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds)
    {
        Menu = new SidebarMenu(driver, timeoutSeconds);
    }

    public void WaitUntilLoaded()
    {
        WaitUrlContains("/inventory.html");
        WaitVisible(_inventoryContainer);
        WaitVisible(_pageTitle);
    }

    public bool IsLoaded()
    {
        return Driver.Url.Contains("/inventory.html", StringComparison.OrdinalIgnoreCase)
            && IsElementDisplayed(_inventoryContainer);
    }

    public string GetTitle() => GetText(_pageTitle);
}
