using System.Text.Json;
using NUnit.Framework;

namespace SauceDemo.Exam.De08.TestData;

public class ProtectedRouteCase
{
    public string CaseName { get; set; } = string.Empty;
    public string RelativeUrl { get; set; } = string.Empty;
    public string ExpectedErrorFragment { get; set; } = string.Empty;

    public override string ToString() => $"{CaseName} ({RelativeUrl})";
}

public static class ProtectedRouteDataSource
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static IEnumerable<TestCaseData> GetProtectedRoutes()
    {
        var baseDir = TestContext.CurrentContext.TestDirectory;
        if (string.IsNullOrWhiteSpace(baseDir))
        {
            baseDir = AppContext.BaseDirectory;
        }

        var filePath = Path.Combine(baseDir, "TestData", "protected_routes.json");
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Không tìm thấy file dữ liệu kiểm thử: {filePath}");
        }

        var json = File.ReadAllText(filePath);
        var cases = JsonSerializer.Deserialize<List<ProtectedRouteCase>>(json, JsonOptions)
            ?? throw new InvalidOperationException("Không thể parse danh sách route từ protected_routes.json");

        foreach (var routeCase in cases)
        {
            yield return new TestCaseData(routeCase).SetName(routeCase.CaseName);
        }
    }
}
