using NUnit.Framework;
using SauceDemo.Exam.De08.Pages;
using SauceDemo.Exam.De08.TestData;

namespace SauceDemo.Exam.De08.Tests;

/// <summary>
/// Kiểm thử bảo vệ phiên (Session Guard) hướng dữ liệu từ TestData/protected_routes.json (Câu 2 & Câu 3).
/// </summary>
[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class SessionGuardTests : BaseTest
{
    [Test]
    [TestCaseSource(typeof(ProtectedRouteDataSource), nameof(ProtectedRouteDataSource.GetProtectedRoutes))]
    public void Unauthenticated_AccessProtectedRoute_ShouldRedirectToLoginWithError(ProtectedRouteCase routeCase)
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);

        loginPage.OpenProtectedRoute(Settings.BaseUrl, routeCase.RelativeUrl);
        loginPage.WaitForRedirectedToLogin(Settings.BaseUrl);

        Assert.Multiple(() =>
        {
            Assert.That(loginPage.IsAtLoginPage(), Is.True, $"Truy cập {routeCase.RelativeUrl} khi chưa đăng nhập phải chuyển về trang Login.");
            Assert.That(loginPage.GetCurrentUrl().TrimEnd('/'), Is.EqualTo(Settings.BaseUrl.TrimEnd('/')));
            Assert.That(loginPage.IsErrorDisplayed(), Is.True, $"Phải hiển thị banner lỗi cho route {routeCase.RelativeUrl}.");
            Assert.That(loginPage.GetErrorMessage(), Does.Contain(routeCase.ExpectedErrorFragment));
        });
    }
}
