using OpenQA.Selenium;

namespace SauceDemo.Exam.De08.Pages;

/// <summary>
/// Page Object cho Burger Menu điều hướng bên trái (Sidebar Menu) của SauceDemo.
/// Xử lý animation 0.5s của react-burger-menu bằng WebDriverWait, không dùng Thread.Sleep.
/// </summary>
public class SidebarMenu : BasePage
{
    private readonly By _burgerMenuButton = By.Id("react-burger-menu-btn");
    private readonly By _closeMenuButton = By.Id("react-burger-cross-btn");
    private readonly By _menuWrap = By.CssSelector(".bm-menu-wrap");
    private readonly By _allItemsLink = By.CssSelector("[data-test='inventory-sidebar-link']");
    private readonly By _aboutLink = By.CssSelector("[data-test='about-sidebar-link']");
    private readonly By _logoutLink = By.CssSelector("[data-test='logout-sidebar-link']");
    private readonly By _resetAppStateLink = By.CssSelector("[data-test='reset-sidebar-link']");

    public SidebarMenu(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    public void OpenMenu()
    {
        Click(_burgerMenuButton);

        // Chờ menu trượt ra hoàn tất: aria-hidden="false", nút X và Logout hiển thị ổn định trong viewport
        Wait.Until(d =>
        {
            var wrap = d.FindElement(_menuWrap);
            var isExpanded = string.Equals(
                wrap.GetAttribute("aria-hidden"),
                "false",
                StringComparison.OrdinalIgnoreCase);

            if (!isExpanded || !wrap.Displayed)
            {
                return false;
            }

            var logout = d.FindElement(_logoutLink);
            var closeBtn = d.FindElement(_closeMenuButton);
            return logout.Displayed && logout.Enabled && logout.Location.X >= 0
                && closeBtn.Displayed && closeBtn.Enabled;
        });
    }

    public void CloseMenu()
    {
        Click(_closeMenuButton);

        // Chờ animation đóng menu (0.5s) hoàn tất: aria-hidden="true" và các mục menu ẩn hoàn toàn
        Wait.Until(d =>
        {
            var wrap = d.FindElement(_menuWrap);
            var isHiddenAttr = string.Equals(
                wrap.GetAttribute("aria-hidden"),
                "true",
                StringComparison.OrdinalIgnoreCase);

            if (!isHiddenAttr)
            {
                return false;
            }

            return !wrap.Displayed
                && !IsElementDisplayed(_logoutLink)
                && !IsElementDisplayed(_closeMenuButton);
        });
    }

    public bool WaitForLogoutClickable()
    {
        var el = WaitClickable(_logoutLink);
        return el.Displayed && el.Enabled;
    }

    public void ClickLogout()
    {
        Wait.Until(d =>
        {
            try
            {
                var logout = d.FindElement(_logoutLink);
                if (!logout.Displayed || !logout.Enabled || logout.Location.X < 0)
                {
                    return false;
                }

                logout.Click();
                return true;
            }
            catch (ElementClickInterceptedException)
            {
                return false;
            }
            catch (ElementNotInteractableException)
            {
                return false;
            }
        });
    }

    public void Logout()
    {
        OpenMenu();
        WaitForLogoutClickable();
        ClickLogout();
    }

    public bool IsMenuOpen()
    {
        var wraps = Driver.FindElements(_menuWrap);
        if (wraps.Count == 0)
        {
            return false;
        }

        var isExpanded = string.Equals(
            wraps[0].GetAttribute("aria-hidden"),
            "false",
            StringComparison.OrdinalIgnoreCase);

        return isExpanded
            && wraps[0].Displayed
            && IsElementDisplayed(_logoutLink)
            && IsElementDisplayed(_allItemsLink)
            && IsElementDisplayed(_aboutLink)
            && IsElementDisplayed(_resetAppStateLink);
    }

    public bool IsMenuClosed()
    {
        var wraps = Driver.FindElements(_menuWrap);
        if (wraps.Count == 0)
        {
            return true;
        }

        var isHiddenAttr = string.Equals(
            wraps[0].GetAttribute("aria-hidden"),
            "true",
            StringComparison.OrdinalIgnoreCase);

        return isHiddenAttr
            && !wraps[0].Displayed
            && !IsElementDisplayed(_logoutLink)
            && !IsElementDisplayed(_closeMenuButton);
    }
}
