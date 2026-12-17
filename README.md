# SauceDemo.Exam.De08 — Đề 08: Sidebar Menu, Logout & Session Guard

[![Automated Tests CI](https://github.com/<GITHUB_OWNER>/<REPO_NAME>/actions/workflows/tests.yml/badge.svg)](https://github.com/<GITHUB_OWNER>/<REPO_NAME>/actions/workflows/tests.yml)

> **Lưu ý nộp bài:** Thay `<GITHUB_OWNER>/<REPO_NAME>` ở dòng badge trên bằng tên tài khoản/tổ chức và tên repository GitHub thật của nhóm trước khi push lên `main`.

## 1. Giới thiệu
- **Môn học:** Kiểm thử nâng cao cùng AI (.NET) — FPT Polytechnic
- **Mã đề:** `DE-08` — Kiểm thử Menu Điều hướng (Burger Menu), Đăng xuất (Logout) & Bảo vệ Phiên (Session Guard)
- **Hệ thống kiểm thử:** `https://www.saucedemo.com/`
- **Thành viên nhóm (4 người):**
  - **Thành viên 1 (Architect / POM):** `<Họ và tên Thành viên 1>` (`<MSSV>`) — Thiết kế `BasePage`, `LoginPage`, `SidebarMenu`, `InventoryPage` và chuẩn hóa locator `private`.
  - **Thành viên 2 (Automation & Explicit Wait):** `<Họ và tên Thành viên 2>` (`<MSSV>`) — Tái cấu trúc `LegacySessionTests`, loại bỏ toàn bộ `Thread.Sleep` bằng `WebDriverWait`.
  - **Thành viên 3 (Data-Driven, Parallel & Report):** `<Họ và tên Thành viên 3>` (`<MSSV>`) — Cấu hình `appsettings.json`, `TestData/protected_routes.json` (6 route), `[Parallelizable(ParallelScope.Fixtures)]`, logging, `.trx` và chụp ảnh lỗi.
  - **Thành viên 4 (AI Audit, Git PR, CI/CD & Docs):** `<Họ và tên Thành viên 4>` (`<MSSV>`) — Thẩm định `AI_Generated_Draft.cs`, lập `AI_Audit_Report.md`, hoàn thiện GitHub Actions CI, quản lý Git PR và `README.md`.

## 2. Công nghệ & Kiến trúc thư mục
- .NET 8 / C# (`net8.0`)
- NUnit 4 (`NUnit` 4.2.2 + `NUnit3TestAdapter` 4.6.0)
- Selenium WebDriver 4.25.0 + `WebDriverWait` (không `Thread.Sleep`)
- GitHub Actions CI (`ubuntu-latest`, Chrome Headless)

```text
SauceDemo.Exam.De08/
├── .github/workflows/tests.yml       # CI/CD chạy test headless & upload .trx/screenshots
├── Config/TestSettings.cs            # Đọc appsettings.json & hỗ trợ HEADLESS env override
├── Pages/
│   ├── BasePage.cs                   # Hàm chờ tường minh dùng chung (WaitVisible/Clickable/Invisible/Url)
│   ├── LoginPage.cs                  # POM trang Login (locator private)
│   ├── SidebarMenu.cs                # POM Burger Menu & xử lý animation 0.5s bằng WebDriverWait
│   └── InventoryPage.cs              # POM trang sản phẩm
├── TestData/
│   ├── protected_routes.json         # 6 route bảo vệ phiên (Data-Driven)
│   └── ProtectedRouteDataSource.cs   # Nạp JSON cho [TestCaseSource]
├── Tests/
│   ├── AssemblyInfo.cs               # LevelOfParallelism(4)
│   ├── BaseTest.cs                   # Khởi tạo WebDriver, log START/END, chụp ảnh FAIL vào screenshots/
│   ├── LegacySessionTests.cs         # Luồng Login -> Burger Menu -> Logout & đóng menu bằng nút X
│   ├── SessionGuardTests.cs          # Kiểm thử 6 route bảo vệ phiên từ JSON
│   └── AI_Generated_Draft.cs         # Code AI sau khi đã thẩm định & sửa lỗi
├── screenshots/                      # Ảnh minh họa kết quả & ảnh chụp màn hình khi test FAIL
├── AI_Audit_Report.md                # Prompt, bảng chọn lọc GIỮ/BỎ/SỬA & biên bản bắt lỗi AI
└── appsettings.json                  # BaseUrl, Browser, Headless, TimeoutSeconds, WindowSize
```

## 3. Hướng dẫn cài đặt & chạy kiểm thử

### Yêu cầu môi trường
- .NET 8 SDK (hoặc .NET SDK hỗ trợ runtime `net8.0`)
- Trình duyệt Google Chrome (hoặc Edge nếu đổi `"Browser": "Edge"` trong `appsettings.json`)

### Chạy kiểm thử thông thường (theo `appsettings.json`)
```bash
dotnet restore
dotnet build --configuration Release
dotnet test --no-build --configuration Release --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults
```

### Chạy chế độ Headless giống CI
**Linux / macOS (bash):**
```bash
HEADLESS=true dotnet test --configuration Release --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults
```

**Windows (PowerShell):**
```powershell
$env:HEADLESS="true"
dotnet test --configuration Release --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults
```

## 4. Kết quả & Ảnh minh họa
- Toàn bộ **10/10 test case** chạy song song theo Fixture (`[Parallelizable(ParallelScope.Fixtures)]`), đạt **XANH 3 lần liên tiếp** ở chế độ Chrome Headless:
  - Run 1: `10/10 Passed` (19 s) — `TestResults/test-run-1.trx`
  - Run 2: `10/10 Passed` (21 s) — `TestResults/test-run-2.trx`
  - Run 3: `10/10 Passed` (17 s) — `TestResults/test-run-3.trx`
- Xem báo cáo thẩm định AI tại [AI_Audit_Report.md](AI_Audit_Report.md).

![Kết quả 3 lần chạy test liên tiếp đều PASS](screenshots/consecutive_3_runs_passed.png)
