using OpenQA.Selenium;

namespace SauceDemo.Exam.De08.Pages;

/// <summary>
/// Page Object cho trang Đăng nhập (https://www.saucedemo.com/).
/// Toàn bộ locator được đóng gói private dùng data-test ổn định.
/// </summary>
public class LoginPage : BasePage
{
    private readonly By _usernameInput = By.CssSelector("[data-test='username']");
    private readonly By _passwordInput = By.CssSelector("[data-test='password']");
    private readonly By _loginButton = By.CssSelector("[data-test='login-button']");
    private readonly By _errorBanner = By.CssSelector("[data-test='error']");

    public LoginPage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    public void Open(string baseUrl)
    {
        Driver.Navigate().GoToUrl(baseUrl);
        WaitUntilLoaded();
    }

    public void OpenProtectedRoute(string baseUrl, string relativeUrl)
    {
        Driver.Navigate().GoToUrl(CombineUrl(baseUrl, relativeUrl));
    }

    public void WaitUntilLoaded()
    {
        WaitVisible(_usernameInput);
        WaitClickable(_loginButton);
    }

    public void WaitForRedirectedToLogin(string baseUrl)
    {
        WaitUrlEquals(baseUrl);
        WaitUntilLoaded();
    }

    public void Login(string username, string password)
    {
        Type(_usernameInput, username);
        Type(_passwordInput, password);
        Click(_loginButton);
    }

    public bool IsAtLoginPage() => IsElementDisplayed(_loginButton) && IsElementDisplayed(_usernameInput);

    public bool IsErrorDisplayed() => WaitVisible(_errorBanner).Displayed;

    public string GetErrorMessage() => GetText(_errorBanner);

    public string GetCurrentUrl() => Driver.Url;
}
