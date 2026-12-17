# BÁO CÁO THẨM ĐỊNH AI (CÂU 5) — ĐỀ 08: Kiểm thử Menu Điều hướng, Đăng xuất & Bảo vệ Phiên (Session Guard)

- **Nhóm:** Nhóm Đề 08 (4 thành viên)
- **Thành viên phụ trách chính (M4):** Thành viên 4 (AI Audit, Git PR, CI/CD & Docs)
- **Nguyên tắc:** *AI soạn, người duyệt — mọi locator, URL và assertion đều đã được đối chiếu trực tiếp trên trang thật `https://www.saucedemo.com/`.*

---

## 1. Prompt đã sử dụng để sinh bộ Test Case

```text
Bạn là QA Automation Engineer sử dụng C# (.NET 8), NUnit 4 và Selenium WebDriver 4.
Hãy đề xuất bộ test case kiểm thử chức năng Burger Menu (mở/đóng menu điều hướng), Đăng xuất (Logout) và Bảo vệ Phiên (Session Guard khi chưa đăng nhập hoặc sau khi Logout) cho hệ thống https://www.saucedemo.com/.
Yêu cầu:
- Trình bày các kịch bản kiểm thử kèm dữ liệu đầu vào, điều kiện tiên quyết và kết quả mong đợi.
- Sử dụng Page Object Model, WebDriverWait (tuyệt đối không dùng Thread.Sleep) và không bịa đặt locator hay đường dẫn URL.
```

## 2. Bảng chọn lọc Test Case (GIỮ / BỎ / SỬA)

| STT | Tên Test Case AI đề xuất | Quyết định (GIỮ / BỎ / SỬA) | Lý do thẩm định |
|-----|---------------------------|-----------------------------|----------------|
| 1 | Đăng nhập -> mở Burger Menu -> chờ Logout clickable -> đăng xuất về Login | **GIỮ** | Đúng luồng nghiệp vụ trọng tâm của đề, kiểm chứng được khả năng chờ animation mở menu của `WebDriverWait`. |
| 2 | Đóng Burger Menu bằng nút X (`#react-burger-cross-btn`) và xác nhận menu ẩn | **GIỮ** | Bao phủ yêu cầu kiểm tra đóng menu mượt mà và xác nhận thuộc tính `aria-hidden="true"` cùng trạng thái ẩn sau transition 0.5s. |
| 3 | Truy cập `/products.html` khi chưa đăng nhập để kiểm tra Session Guard | **SỬA** | AI bịa/nhầm URL `/products.html` (thực tế trang `saucedemo.com` trả về trang trắng 404). Sửa thành 6 route thật: `/inventory.html`, `/cart.html`, `/checkout-step-one.html`, `/checkout-step-two.html`, `/checkout-complete.html`, `/inventory-item.html?id=4` và chạy Data-Driven từ `TestData/protected_routes.json`. |
| 4 | Sau khi Logout, truy cập lại `/inventory.html` bằng URL trực tiếp hoặc nút Back | **SỬA** | Sửa theo hướng kiểm thử trực tiếp URL `/inventory.html` sau khi Logout và assert đầy đủ: bị chuyển về `https://www.saucedemo.com/` kèm chuỗi `"can only access '/inventory.html' when you are logged in"` (thay vì chỉ kiểm tra banner hiển thị chung chung). |
| 5 | Kiểm thử nút "Change Password" và "User Profile" trong Burger Menu | **BỎ** | AI tự bịa tính năng không tồn tại. Trên `saucedemo.com`, Burger Menu thực tế chỉ có 4 mục: `All Items`, `About`, `Logout`, `Reset App State`. |
| 6 | Kiểm thử Session Timeout tự động hết hạn sau 30 phút không thao tác | **BỎ** | `saucedemo.com` là ứng dụng client-side SPA dùng cookie `session-username` không có cơ chế server-side idle timeout 30 phút; không phù hợp để chạy trong bộ test CI 60 giây. |

## 3. Biên bản Bắt lỗi AI (Đối chiếu `Tests/AI_Generated_Draft.cs` trên trang thật)

| STT | Loại lỗi | Đoạn code AI viết sai | Giải thích vì sao sai & Cách phát hiện trên trang thật | Cách nhóm đã sửa |
|-----|----------|-----------------------|--------------------------------------------------------|------------------|
| 1 | **Thiếu bước tiền điều kiện & Sai cấu trúc NUnit** | `public void LogoutAndVerifyGuard_AIDraft(IWebDriver driver)` (không kế thừa `BaseTest`, không có `[Test]`, không đăng nhập trước khi bấm menu) | NUnit không thể chạy method có tham số `IWebDriver` nếu không truyền dữ liệu, đồng thời khi vừa mở trang chưa login sẽ không có `#react-burger-menu-btn` trong DOM (`NoSuchElementException`). | Cho class kế thừa `BaseTest`, gắn `[TestFixture]`, `[Parallelizable(ParallelScope.Fixtures)]`, `[Test]` và thực hiện `loginPage.Open(...)` + `loginPage.Login(...)` trước khi thao tác menu. |
| 2 | **Dùng `Thread.Sleep` gây flaky** | `Thread.Sleep(500);` | Cứng nhắc, lãng phí thời gian nếu menu mở nhanh hơn và dễ fail nếu máy/CI chậm hơn 500ms trong lúc `.bm-menu-wrap` chạy transition `0.5s`. | Thay bằng `WebDriverWait` trong `SidebarMenu.OpenMenu()` và `WaitForLogoutClickable()`, chờ `aria-hidden="false"` và nút Logout `Displayed && Enabled && Location.X >= 0`. |
| 3 | **Locator bịa đặt** | `driver.FindElement(By.Id("btn-logout")).Click();` | Kiểm tra DevTools trên `saucedemo.com` xác nhận không có phần tử nào có `id="btn-logout"`. Locator thật là `id="logout_sidebar_link"` và `data-test="logout-sidebar-link"`. | Đóng gói `private readonly By _logoutLink = By.CssSelector("[data-test='logout-sidebar-link']");` vào `Pages/SidebarMenu.cs`, test không gọi `By.*` trực tiếp. |
| 4 | **Sai URL nghiệp vụ** | `driver.Navigate().GoToUrl("https://www.saucedemo.com/products.html");` | Kiểm tra trực tiếp trên `https://www.saucedemo.com/products.html` trả về trang 404 rỗng (không có `[data-test='error']` và không redirect về login). Route danh sách sản phẩm thật là `/inventory.html`. | Sửa thành điều hướng tới `/inventory.html` thông qua `loginPage.OpenProtectedRoute(Settings.BaseUrl, "/inventory.html")` (không hardcode URL). |
| 5 | **Assertion lỏng lẻo & Vi phạm POM** | `Assert.That(driver.FindElement(By.CssSelector("[data-test='error']")).Displayed, Is.True);` | Gọi trực tiếp `driver.FindElement(By.*)` ngay trong lớp Test (vi phạm POM), và chỉ check `.Displayed` mà không xác minh đã redirect về Login URL hay nội dung lỗi yêu cầu đăng nhập. | Gọi qua `LoginPage` (`IsAtLoginPage()`, `IsErrorDisplayed()`, `GetErrorMessage()`), assert cả URL redirect lẫn nội dung `"can only access '/inventory.html' when you are logged in"`. |

## 4. Checklist thẩm định 6 điểm cho Code AI sinh ra
- [x] 1. Không còn `Thread.Sleep` trong toàn bộ dự án.
- [x] 2. Mọi locator đều đã kiểm chứng tồn tại trên DevTools của `saucedemo.com` (ưu tiên `data-test` / `id`).
- [x] 3. Đúng chuẩn Page Object Model (locator để `private` trong Page, Test không gọi trực tiếp `By.*`).
- [x] 4. Assertion kiểm tra đúng nghiệp vụ thực tế (không assert lỏng lẻo hoặc bịa nội dung).
- [x] 5. Không hardcode URL/credentials/dữ liệu test (đã tách ra `appsettings.json` và `TestData/*.json`).
- [x] 6. Chạy xanh ổn định 3 lần liên tiếp ở cả local và Chrome headless CI.
