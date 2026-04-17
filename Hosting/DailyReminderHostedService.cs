using ChecklistApi.Data;
using ChecklistApi.Definitions;
using ChecklistApi.Options;
using ChecklistApi.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ChecklistApi.Hosting;

/// <summary>
/// Mỗi ngày (theo giờ local): nhắc nhân viên chưa đủ 3 checklist; gửi cảnh báo tổng hợp nếu có bản ghi lỗi &gt; ngưỡng.
/// </summary>
public sealed class DailyReminderHostedService(
    IServiceScopeFactory scopeFactory,
    IOptions<ReminderOptions> reminderOptions,
    IOptions<AlertOptions> alertOptions,
    ILogger<DailyReminderHostedService> log) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var delay = ComputeDelayUntilNextRun();
            if (delay > TimeSpan.Zero)
                await Task.Delay(delay, stoppingToken);

            if (stoppingToken.IsCancellationRequested)
                break;

            try
            {
                await RunOnceAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                log.LogError(ex, "Daily reminder job failed");
            }

            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }

    private TimeSpan ComputeDelayUntilNextRun()
    {
        var opt = reminderOptions.Value;
        var tz = TimeZoneInfo.FindSystemTimeZoneById(opt.TimeZoneId);
        var nowLocal = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz);

        if (!TimeSpan.TryParse(opt.DailyRunLocalTime, out var runAt))
            runAt = new TimeSpan(16, 0, 0);

        var targetToday = nowLocal.Date + runAt;
        var next = nowLocal <= targetToday ? targetToday : targetToday.AddDays(1);
        return next - nowLocal;
    }

    private async Task RunOnceAsync(CancellationToken ct)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ChecklistDbContext>();
        var email = scope.ServiceProvider.GetRequiredService<IEmailService>();

        var opt = reminderOptions.Value;
        var alerts = alertOptions.Value;
        var tz = TimeZoneInfo.FindSystemTimeZoneById(opt.TimeZoneId);
        var todayLocal = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz).Date;

        var expectedCount = ChecklistCatalog.All.Count;

        foreach (var raw in opt.StaffEmails.Where(e => !string.IsNullOrWhiteSpace(e)))
        {
            var staff = raw.Trim();
            var submittedKeys = await db.ChecklistResults.AsNoTracking()
                .Where(r => r.SubmitterEmail == staff && r.CheckDate == todayLocal)
                .Select(r => r.ChecklistKey)
                .ToListAsync(ct);

            var done = submittedKeys.Distinct().Count();
            if (done >= expectedCount)
                continue;

            var missing = ChecklistCatalog.All
                .Select(c => c.Key)
                .Except(submittedKeys)
                .ToList();

            var body = $"Xin chào,\n\nHôm nay ({todayLocal:yyyy-MM-dd}) bạn mới hoàn thành {done}/{expectedCount} checklist.\n" +
                       string.Join("\n", missing.Select(k =>
                       {
                           var t = ChecklistCatalog.Find(k)?.Title ?? k;
                           return $"- Chưa có: {t} ({k})";
                       })) +
                       "\n\nVui lòng hoàn tất trong ngày.";

            await email.SendAsync(staff, "[Nhắc checklist] Chưa hoàn thành trong ngày", body, null, ct);
        }

        var bad = await db.ChecklistResults.AsNoTracking()
            .Where(r => r.CheckDate == todayLocal && r.TotalErrors > alerts.ErrorThreshold)
            .OrderByDescending(r => r.TotalErrors)
            .ToListAsync(ct);

        if (bad.Count == 0 || alerts.ManagerEmails.Count == 0)
            return;

        var summary = string.Join(Environment.NewLine, bad.Select(r =>
            $"- {r.ChecklistTitle} | {r.SubmitterName} | lỗi: {r.TotalErrors} | {r.SubmitterEmail}"));

        var alertBody =
            $"Tổng hợp {todayLocal:yyyy-MM-dd}: có {bad.Count} bản ghi vượt ngưỡng {alerts.ErrorThreshold} lỗi.\n\n{summary}";

        foreach (var mgr in alerts.ManagerEmails.Where(e => !string.IsNullOrWhiteSpace(e)))
            await email.SendAsync(mgr.Trim(), "[Cron] Cảnh báo checklist — lỗi vượt ngưỡng", alertBody, null, ct);
    }
}
