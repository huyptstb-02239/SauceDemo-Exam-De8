using NUnit.Framework;
using SauceDemo.Exam.De08.Pages;

namespace SauceDemo.Exam.De08.Tests;

/// <summary>
/// Phiên bản đã được thẩm định, sửa toàn bộ lỗi AI và chuẩn hóa theo POM + BaseTest + WebDriverWait (Câu 5).
/// Chi tiết các lỗi đã bắt được ghi trong AI_Audit_Report.md.
/// </summary>
[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class AI_Generated_SessionDraft : BaseTest
{
    [Test]
    public void LogoutAndVerifyGuard_AuditedAndFixed()
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);
        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds);

        // Sửa lỗi thiếu bước đăng nhập và hardcode URL
        loginPage.Open(Settings.BaseUrl);
        loginPage.Login(Settings.Username, Settings.Password);
        inventoryPage.WaitUntilLoaded();

        // Sửa lỗi Thread.Sleep(500) và locator bịa #btn-logout -> dùng SidebarMenu POM + WebDriverWait
        inventoryPage.Menu.Logout();
        loginPage.WaitForRedirectedToLogin(Settings.BaseUrl);

        // Sửa lỗi sai URL /products.html (404 trên saucedemo) -> dùng route thật /inventory.html
        loginPage.OpenProtectedRoute(Settings.BaseUrl, "/inventory.html");
        loginPage.WaitForRedirectedToLogin(Settings.BaseUrl);

        Assert.Multiple(() =>
        {
            Assert.That(loginPage.IsAtLoginPage(), Is.True, "Phải chuyển hướng về trang Login sau khi truy cập trái phép.");
            Assert.That(loginPage.IsErrorDisplayed(), Is.True, "Phải hiển thị banner lỗi bảo vệ phiên.");
            Assert.That(
                loginPage.GetErrorMessage(),
                Does.Contain("can only access '/inventory.html' when you are logged in"),
                "Thông báo lỗi phải khớp chính xác thông báo thực tế trên saucedemo.com.");
        });
    }
}
