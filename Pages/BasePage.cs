using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SauceDemo.Exam.De08.Pages;

/// <summary>
/// Lớp cơ sở cho Page Object Model (Câu 1 & Câu 2).
/// Cung cấp các hàm tìm phần tử và tương tác kèm chờ tường minh (WebDriverWait),
/// tuyệt đối không sử dụng Thread.Sleep.
/// </summary>
public abstract class BasePage
{
    protected readonly IWebDriver Driver;
    protected readonly WebDriverWait Wait;

    protected BasePage(IWebDriver driver, int timeoutSeconds = 10)
    {
        Driver = driver;
        Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
        Wait.IgnoreExceptionTypes(
            typeof(NoSuchElementException),
            typeof(StaleElementReferenceException));
    }

    protected IWebElement WaitVisible(By locator)
    {
        return Wait.Until(d =>
        {
            var el = d.FindElement(locator);
            return el.Displayed ? el : null!;
        });
    }

    protected IWebElement WaitClickable(By locator)
    {
        return Wait.Until(d =>
        {
            var el = d.FindElement(locator);
            return (el.Displayed && el.Enabled) ? el : null!;
        });
    }

    protected bool WaitInvisible(By locator)
    {
        return Wait.Until(d =>
        {
            try
            {
                var elements = d.FindElements(locator);
                return elements.Count == 0 || elements.All(e => !e.Displayed);
            }
            catch (StaleElementReferenceException)
            {
                return true;
            }
        });
    }

    protected bool WaitAttributeEquals(By locator, string attributeName, string expectedValue)
    {
        return Wait.Until(d =>
        {
            var el = d.FindElement(locator);
            return string.Equals(
                el.GetAttribute(attributeName),
                expectedValue,
                StringComparison.OrdinalIgnoreCase);
        });
    }

    protected bool WaitUrlContains(string fragment)
    {
        return Wait.Until(d =>
            d.Url.Contains(fragment, StringComparison.OrdinalIgnoreCase));
    }

    protected bool WaitUrlEquals(string expectedUrl)
    {
        var normalizedExpected = expectedUrl.TrimEnd('/');
        return Wait.Until(d =>
            string.Equals(
                d.Url.TrimEnd('/'),
                normalizedExpected,
                StringComparison.OrdinalIgnoreCase));
    }

    protected void Click(By locator) => WaitClickable(locator).Click();

    protected void Type(By locator, string text)
    {
        var el = WaitVisible(locator);
        el.Clear();
        el.SendKeys(text);
    }

    protected string GetText(By locator) => WaitVisible(locator).Text;

    protected bool IsElementDisplayed(By locator)
    {
        try
        {
            var elements = Driver.FindElements(locator);
            return elements.Count > 0 && elements[0].Displayed;
        }
        catch (NoSuchElementException)
        {
            return false;
        }
        catch (StaleElementReferenceException)
        {
            return false;
        }
    }

    protected static string CombineUrl(string baseUrl, string relativeUrl)
    {
        return $"{baseUrl.TrimEnd('/')}/{relativeUrl.TrimStart('/')}";
    }
}
