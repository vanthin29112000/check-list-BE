namespace ChecklistApi.Options;

public sealed class ReminderOptions
{
    public const string SectionName = "Reminder";

    /// <summary>Múi giờ Windows, ví dụ "SE Asia Standard Time".</summary>
    public string TimeZoneId { get; set; } = "SE Asia Standard Time";

    /// <summary>Giờ chạy job hàng ngày (local), ví dụ 16:00.</summary>
    public string DailyRunLocalTime { get; set; } = "16:00";

    public List<string> StaffEmails { get; set; } = [];
}

public sealed class AlertOptions
{
    public const string SectionName = "Alerts";

    public List<string> ManagerEmails { get; set; } = [];

    /// <summary>Ngưỡng lỗi để gửi cảnh báo cho quản lý.</summary>
    public int ErrorThreshold { get; set; } = 5;
}

public sealed class SmtpOptions
{
    public const string SectionName = "Smtp";

    public string? Host { get; set; }
    public int Port { get; set; } = 587;
    public bool UseSsl { get; set; } = true;
    public string? User { get; set; }
    public string? Password { get; set; }
    public string From { get; set; } = "noreply@localhost";
}
