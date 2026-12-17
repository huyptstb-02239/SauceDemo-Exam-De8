using NUnit.Framework;
using SauceDemo.Exam.De08.Pages;

namespace SauceDemo.Exam.De08.Tests;

/// <summary>
/// Bộ test đã tái cấu trúc từ LegacySessionTests (Câu 1 & Câu 2):
/// - Áp dụng hoàn toàn Page Object Model (LoginPage, InventoryPage, SidebarMenu).
/// - Loại bỏ hoàn toàn Thread.Sleep và locator trực tiếp trong file Test.
/// - Chạy song song theo Fixture ([Parallelizable(ParallelScope.Fixtures)]).
/// </summary>
[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class LegacySessionTests : BaseTest
{
    [Test]
    public void Login_OpenBurgerMenu_WaitLogoutClickable_AndLogout_ShouldRedirectToLogin()
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);
        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds);

        loginPage.Open(Settings.BaseUrl);
        loginPage.Login(Settings.Username, Settings.Password);
        inventoryPage.WaitUntilLoaded();

        Assert.That(inventoryPage.IsLoaded(), Is.True, "Phải đăng nhập thành công vào trang Inventory.");

        inventoryPage.Menu.OpenMenu();
        Assert.That(inventoryPage.Menu.WaitForLogoutClickable(), Is.True, "Nút Logout phải khả dụng (clickable) sau khi mở menu.");

        inventoryPage.Menu.ClickLogout();
        loginPage.WaitForRedirectedToLogin(Settings.BaseUrl);

        Assert.Multiple(() =>
        {
            Assert.That(loginPage.IsAtLoginPage(), Is.True, "Sau khi Logout phải quay về trang Login.");
            Assert.That(loginPage.GetCurrentUrl().TrimEnd('/'), Is.EqualTo(Settings.BaseUrl.TrimEnd('/')));
        });
    }

    [Test]
    public void BurgerMenu_CloseWithCrossButton_ShouldHideMenu()
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);
        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds);

        loginPage.Open(Settings.BaseUrl);
        loginPage.Login(Settings.Username, Settings.Password);
        inventoryPage.WaitUntilLoaded();

        inventoryPage.Menu.OpenMenu();
        Assert.That(inventoryPage.Menu.IsMenuOpen(), Is.True, "Menu phải ở trạng thái mở trước khi bấm nút X.");

        inventoryPage.Menu.CloseMenu();

        Assert.That(inventoryPage.Menu.IsMenuClosed(), Is.True, "Menu phải ẩn hoàn toàn sau khi bấm nút đóng X (#react-burger-cross-btn).");
    }

    [Test]
    public void AfterLogout_AccessProtectedRouteDirectly_ShouldRedirectToLoginWithError()
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);
        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds);

        loginPage.Open(Settings.BaseUrl);
        loginPage.Login(Settings.Username, Settings.Password);
        inventoryPage.WaitUntilLoaded();

        inventoryPage.Menu.Logout();
        loginPage.WaitForRedirectedToLogin(Settings.BaseUrl);

        loginPage.OpenProtectedRoute(Settings.BaseUrl, "/inventory.html");
        loginPage.WaitForRedirectedToLogin(Settings.BaseUrl);

        Assert.Multiple(() =>
        {
            Assert.That(loginPage.IsAtLoginPage(), Is.True, "Sau khi Logout, truy cập /inventory.html phải bị chuyển về trang Login.");
            Assert.That(loginPage.IsErrorDisplayed(), Is.True, "Phải hiển thị thông báo lỗi yêu cầu đăng nhập.");
            Assert.That(loginPage.GetErrorMessage(), Does.Contain("can only access '/inventory.html' when you are logged in"));
        });
    }
}
