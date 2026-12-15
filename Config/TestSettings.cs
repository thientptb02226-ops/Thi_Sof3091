using System.Globalization;
using Microsoft.Extensions.Configuration;

namespace SauceDemo.Exam.De10.Config;

public sealed class TestSettings
{
    public string BaseUrl { get; init; } = "";
    public string Browser { get; init; } = "";
    public bool Headless { get; set; }
    public int TimeoutSeconds { get; init; }
    public string WindowSize { get; init; } = "";

    public static TestSettings Load()
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        var settings = config.Get<TestSettings>() ??
            throw new InvalidDataException("Không đọc được cấu hình appsettings.json.");

        if (bool.TryParse(Environment.GetEnvironmentVariable("HEADLESS"), out var headless))
        {
            settings.Headless = headless;
        }

        settings.Validate();
        return settings;
    }

    private void Validate()
    {
        if (!Uri.TryCreate(BaseUrl, UriKind.Absolute, out var url) ||
            (url.Scheme != Uri.UriSchemeHttps && url.Scheme != Uri.UriSchemeHttp))
        {
            throw new InvalidDataException("BaseUrl phải là URL HTTP hoặc HTTPS tuyệt đối.");
        }

        if (!string.Equals(Browser, "Chrome", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidDataException($"Trình duyệt '{Browser}' không được hỗ trợ. Hãy chọn Chrome.");
        }

        if (TimeoutSeconds <= 0)
        {
            throw new InvalidDataException("TimeoutSeconds phải lớn hơn 0.");
        }

        var dimensions = WindowSize.Split(',');
        if (dimensions.Length != 2 || dimensions.Any(dimension =>
                !int.TryParse(dimension, NumberStyles.None, CultureInfo.InvariantCulture, out var pixels) || pixels <= 0))
        {
            throw new InvalidDataException("WindowSize phải có dạng chiều_rộng,chiều_cao (ví dụ 1920,1080).");
        }
    }
}
