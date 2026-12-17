using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using SauceDemo.Exam.De08.Config;

namespace SauceDemo.Exam.De08.Tests;

/// <summary>
/// Lớp cơ sở cho mọi Test Fixture (Câu 3 & Câu 4).
/// - Đọc cấu hình từ appsettings.json qua TestSettings (BaseUrl, Browser, Headless, TimeoutSeconds, WindowSize).
/// - Ghi log bắt đầu/kết thúc từng test bằng TestContext.Progress.WriteLine.
/// - Tự động chụp ảnh màn hình vào thư mục screenshots/ khi test FAIL.
/// </summary>
public abstract class BaseTest
{
    protected IWebDriver Driver = null!;
    protected TestSettings Settings = null!;

    [SetUp]
    public void BaseSetUp()
    {
        Settings = TestSettings.Load();
        Driver = CreateDriver(Settings);

        Driver.Manage().Timeouts().ImplicitWait = TimeSpan.Zero;
        Driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(Math.Max(Settings.TimeoutSeconds * 3, 30));

        TestContext.Progress.WriteLine(
            $"[START] {TestContext.CurrentContext.Test.FullName} | Browser={Settings.Browser} | Headless={Settings.Headless} | Timeout={Settings.TimeoutSeconds}s | Thread={Environment.CurrentManagedThreadId}");
    }

    [TearDown]
    public void BaseTearDown()
    {
        try
        {
            var outcome = TestContext.CurrentContext.Result.Outcome.Status;
            TestContext.Progress.WriteLine(
                $"[END]   {TestContext.CurrentContext.Test.FullName} | Status={outcome} | Thread={Environment.CurrentManagedThreadId}");

            if (outcome == TestStatus.Failed)
            {
                CaptureFailureScreenshot(TestContext.CurrentContext.Test.Name);
            }
        }
        finally
        {
            Driver?.Quit();
            Driver?.Dispose();
        }
    }

    private static IWebDriver CreateDriver(TestSettings settings)
    {
        if (string.Equals(settings.Browser, "Edge", StringComparison.OrdinalIgnoreCase))
        {
            var edgeOptions = new EdgeOptions();
            if (settings.Headless)
            {
                edgeOptions.AddArgument("--headless=new");
            }
            edgeOptions.AddArgument($"--window-size={settings.WindowSize}");
            edgeOptions.AddArgument("--no-sandbox");
            edgeOptions.AddArgument("--disable-dev-shm-usage");
            return new EdgeDriver(edgeOptions);
        }

        if (!string.Equals(settings.Browser, "Chrome", StringComparison.OrdinalIgnoreCase))
        {
            throw new NotSupportedException($"Trình duyệt '{settings.Browser}' chưa được hỗ trợ trong cấu hình.");
        }

        var chromeOptions = new ChromeOptions();
        if (settings.Headless)
        {
            chromeOptions.AddArgument("--headless=new");
        }

        chromeOptions.AddArgument($"--window-size={settings.WindowSize}");
        chromeOptions.AddArgument("--no-sandbox");
        chromeOptions.AddArgument("--disable-dev-shm-usage");
        chromeOptions.AddArgument("--disable-gpu");

        return new ChromeDriver(chromeOptions);
    }

    private void CaptureFailureScreenshot(string testName)
    {
        if (Driver is not ITakesScreenshot screenshotTaker)
        {
            return;
        }

        try
        {
            var screenshotsDir = ResolveScreenshotsDirectory();
            Directory.CreateDirectory(screenshotsDir);

            var sanitizedName = SanitizeFileName(testName);
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
            var filePath = Path.Combine(screenshotsDir, $"FAIL_{sanitizedName}_{timestamp}.png");

            var screenshot = screenshotTaker.GetScreenshot();
            screenshot.SaveAsFile(filePath);

            TestContext.AddTestAttachment(filePath, "Failure Screenshot");
            TestContext.Progress.WriteLine($"[SCREENSHOT] Saved failure screenshot: {filePath}");
        }
        catch (Exception ex)
        {
            TestContext.Progress.WriteLine($"[SCREENSHOT_ERROR] {ex.Message}");
        }
    }

    private static string ResolveScreenshotsDirectory()
    {
        var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "SauceDemo.Exam.De08.csproj")))
            {
                return Path.Combine(dir.FullName, "screenshots");
            }
            dir = dir.Parent;
        }

        return Path.Combine(TestContext.CurrentContext.WorkDirectory, "screenshots");
    }

    private static string SanitizeFileName(string name)
    {
        var invalidChars = Path.GetInvalidFileNameChars();
        var cleaned = new string(name.Select(c => invalidChars.Contains(c) ? '_' : c).ToArray());
        return cleaned.Length > 80 ? cleaned[..80] : cleaned;
    }
}
