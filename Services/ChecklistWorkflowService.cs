using ChecklistApi.Data;
using ChecklistApi.Definitions;
using ChecklistApi.Dto;
using ChecklistApi.Models.Entities;
using ChecklistApi.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ChecklistApi.Services;

public sealed class ChecklistWorkflowService(
    ChecklistDbContext db,
    IEmailService email,
    IChecklistPdfReportService pdfReportService,
    IConfiguration config,
    IOptions<AlertOptions> alertOptions,
    ILogger<ChecklistWorkflowService> log)
{
    private static readonly TimeZoneInfo Gmt7 = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
    public ChecklistDefinitionsResponse GetDefinitions() =>
        new()
        {
            Checklists = ChecklistCatalog.All.Select(c => new ChecklistDefinitionDto
            {
                Key = c.Key,
                Title = c.Title,
                Groups = c.Groups.Select(g => new ChecklistGroupDto
                {
                    Title = g.Title,
                    Items = g.Items.Select(i => new ChecklistItemDto
                    {
                        Key = i.Key,
                        Label = i.Label,
                        Standard = i.Standard,
                        Type = i.Type,
                        Subchecks = i.Subchecks?.Select(s => new ChecklistSubcheckDto
                        {
                            Key = s.Key,
                            Label = s.Label,
                        }).ToList(),
                    }).ToList(),
                }).ToList(),
            }).ToList(),
        };

    public async Task<SubmitChecklistResponse> SubmitAsync(SubmitChecklistRequest req, CancellationToken ct)
    {
        var def = ChecklistCatalog.Find(req.ChecklistKey)
                  ?? throw new InvalidOperationException($"Checklist không tồn tại: {req.ChecklistKey}");

        var expected = ChecklistCatalog.FlattenItems(def.Key);
        var responseKeys = req.Responses.Select(r => r.ItemKey).ToHashSet(StringComparer.OrdinalIgnoreCase);

        if (responseKeys.Count != expected.Count || !expected.Keys.All(responseKeys.Contains))
            throw new InvalidOperationException("Danh sách mục không khớp định nghĩa checklist.");

        var checkDate = DateTime.SpecifyKind(req.CheckDate.Date, DateTimeKind.Unspecified);

        var exists = await db.ChecklistResults.AnyAsync(
            r => r.ChecklistKey == def.Key
                 && r.SubmitterEmail == req.SubmitterEmail.Trim()
                 && r.CheckDate == checkDate,
            ct);

        if (exists)
            throw new InvalidOperationException("Đã có bản ghi cho checklist này trong ngày với cùng email.");

        var details = new List<ChecklistResultDetail>();
        foreach (var r in req.Responses)
        {
            var item = expected[r.ItemKey];
            if (item.Item.Type != "pass_fail")
                throw new InvalidOperationException($"Loại item không hỗ trợ: {item.Item.Type}");

            var defSubs = item.Item.Subchecks;
            IReadOnlyList<SubcheckResponseDto>? subResponses = r.Subchecks;
            if (defSubs is { Count: > 0 })
            {
                if (subResponses is null || subResponses.Count == 0)
                    throw new InvalidOperationException($"Thiếu kết quả kiểm tra ổ đĩa cho mục: {item.Item.Label}");

                var byKey = subResponses.ToDictionary(x => x.Key, x => x.Passed, StringComparer.OrdinalIgnoreCase);
                foreach (var sc in defSubs)
                {
                    if (!byKey.TryGetValue(sc.Key, out _))
                        throw new InvalidOperationException($"Thiếu mục con \"{sc.Label}\" ({sc.Key}) cho: {item.Item.Label}");
                }

                if (byKey.Keys.Any(k => defSubs.All(d => !string.Equals(d.Key, k, StringComparison.OrdinalIgnoreCase))))
                    throw new InvalidOperationException($"Mục con không hợp lệ cho: {item.Item.Label}");
            }
            else if (subResponses is { Count: > 0 })
            {
                throw new InvalidOperationException($"Mục \"{item.Item.Label}\" không có kiểm tra ổ đĩa, bỏ trường subchecks.");
            }

            var subFailedLabels = new List<string>();
            if (defSubs is { Count: > 0 } && subResponses != null)
            {
                var map = subResponses.ToDictionary(x => x.Key, x => x.Passed, StringComparer.OrdinalIgnoreCase);
                foreach (var sc in defSubs)
                {
                    if (!map.TryGetValue(sc.Key, out var ok) || !ok)
                        subFailedLabels.Add(sc.Label);
                }
            }

            var effectivePassed = r.Passed && subFailedLabels.Count == 0;
            var userNote = string.IsNullOrWhiteSpace(r.Note) ? null : r.Note.Trim();
            string? note = userNote;
            if (subFailedLabels.Count > 0)
            {
                var auto = "Kiểm tra dung lượng/ổ đĩa chưa đạt: " + string.Join("; ", subFailedLabels);
                note = string.IsNullOrEmpty(userNote) ? auto : $"{userNote} | {auto}";
            }

            details.Add(new ChecklistResultDetail
            {
                Id = Guid.NewGuid(),
                ItemKey = item.Item.Key,
                GroupTitle = item.GroupTitle,
                Label = item.Item.Label,
                Standard = item.Item.Standard,
                Passed = effectivePassed,
                Note = note,
            });
        }

        var failures = details.Where(d => !d.Passed).ToList();
        var totalErrors = failures.Count;

        var result = new ChecklistResult
        {
            Id = Guid.NewGuid(),
            ChecklistKey = def.Key,
            ChecklistTitle = def.Title,
            SubmitterName = req.SubmitterName.Trim(),
            SubmitterEmail = req.SubmitterEmail.Trim(),
            CheckDate = checkDate,
            TotalErrors = totalErrors,
            CreatedAtUtc = DateTime.UtcNow,
            ApprovalToken = Guid.NewGuid().ToString("N"),
            IsApproved = false,
            ApprovedAtUtc = null,
            Details = details,
        };

        db.ChecklistResults.Add(result);
        await db.SaveChangesAsync(ct);

        var approvalLink = BuildApprovalLink(result.ApprovalToken);
        await SendSubmitEmailsAsync(result, failures, ct);

        return new SubmitChecklistResponse
        {
            ResultId = result.Id,
            TotalErrors = totalErrors,
            FailureLabels = failures.Select(f => f.Label).ToList(),
            ApprovalLink = approvalLink,
        };
    }

    private async Task SendSubmitEmailsAsync(ChecklistResult result, IReadOnlyList<ChecklistResultDetail> failures,
        CancellationToken ct)
    {
        var approvalLink = BuildApprovalLink(result.ApprovalToken);
        var body = BuildSubmitBody(result, failures);
        var bodyWithApprovalLink = $"{body}\n\nLink duyệt hồ sơ checklist:\n{approvalLink}";
        var subject = $"[Checklist] {result.ChecklistTitle} — {result.TotalErrors} lỗi — {result.SubmitterName}";
        var attachment = new EmailAttachment(
            FileName: $"checklist-{result.ChecklistKey}-{result.CheckDate:yyyyMMdd}.pdf",
            Content: pdfReportService.Generate(result),
            ContentType: "application/pdf");

        try
        {
            await email.SendAsync(result.SubmitterEmail, subject, bodyWithApprovalLink, [attachment], ct);
        }
        catch (Exception ex)
        {
            log.LogError(ex, "Gửi email xác nhận submit thất bại");
        }

        var alerts = alertOptions.Value;
        var managerBody = bodyWithApprovalLink;
        if (result.TotalErrors > alerts.ErrorThreshold)
        {
            var alertBody =
                $"Cảnh báo: checklist vượt ngưỡng lỗi ({alerts.ErrorThreshold}).\n\n{managerBody}";
            foreach (var mgr in alerts.ManagerEmails.Where(e => !string.IsNullOrWhiteSpace(e)))
            {
                try
                {
                    await email.SendAsync(mgr.Trim(),
                        $"[CẢNH BÁO] {result.ChecklistTitle} — {result.TotalErrors} lỗi",
                        alertBody, [attachment], ct);
                }
                catch (Exception ex)
                {
                    log.LogError(ex, "Gửi email cảnh báo quản lý thất bại: {Manager}", mgr);
                }
            }
        }
        else
        {
            foreach (var mgr in alerts.ManagerEmails.Where(e => !string.IsNullOrWhiteSpace(e)))
            {
                try
                {
                    await email.SendAsync(mgr.Trim(),
                        $"[DUYỆT] {result.ChecklistTitle} — {result.SubmitterName}",
                        managerBody, [attachment], ct);
                }
                catch (Exception ex)
                {
                    log.LogError(ex, "Gửi email duyệt cho quản lý thất bại: {Manager}", mgr);
                }
            }
        }
    }

    private static string BuildSubmitBody(ChecklistResult result, IReadOnlyList<ChecklistResultDetail> failures)
    {
        var lines = new List<string>
        {
            $"Người check: {result.SubmitterName} <{result.SubmitterEmail}>",
            $"Checklist: {result.ChecklistTitle} ({result.ChecklistKey})",
            $"Ngày kiểm tra: {result.CheckDate:dd/MM/yyyy}",
            $"Ngày giờ gửi: {TimeZoneInfo.ConvertTimeFromUtc(result.CreatedAtUtc, Gmt7):dd/MM/yyyy HH:mm} (GMT+7)",
            $"Tổng lỗi: {result.TotalErrors}",
            "",
            "Danh sách lỗi (Không đạt):",
        };

        if (failures.Count == 0)
            lines.Add("(Không có)");
        else
        {
            foreach (var f in failures)
            {
                var note = string.IsNullOrEmpty(f.Note) ? "" : $" — Ghi chú: {f.Note}";
                lines.Add($"- [{f.GroupTitle}] {f.Label}: {f.Standard}{note}");
            }
        }

        return string.Join(Environment.NewLine, lines);
    }

    public async Task<HistoryResponse> GetHistoryAsync(HistoryQuery q, CancellationToken ct)
    {
        var query = db.ChecklistResults.AsNoTracking().Include(r => r.Details).AsQueryable();

        if (!string.IsNullOrWhiteSpace(q.ChecklistKey))
            query = query.Where(r => r.ChecklistKey == q.ChecklistKey);
        if (q.CheckDate.HasValue)
        {
            var targetDate = DateTime.SpecifyKind(q.CheckDate.Value.Date, DateTimeKind.Unspecified);
            query = query.Where(r => r.CheckDate == targetDate);
        }

        var total = await query.CountAsync(ct);
        var page = Math.Max(1, q.Page);
        var size = Math.Clamp(q.PageSize, 1, 100);

        var items = await query
            .OrderByDescending(r => r.CreatedAtUtc)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(ct);

        return new HistoryResponse
        {
            Total = total,
            Items = items.Select(MapRow).ToList(),
        };
    }

    public async Task<DashboardResponse> GetDashboardAsync(DashboardQuery q, CancellationToken ct)
    {
        var query = db.ChecklistResults.AsNoTracking().Include(r => r.Details).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q.ChecklistKey))
            query = query.Where(r => r.ChecklistKey == q.ChecklistKey);

        if (q.FromDate.HasValue)
            query = query.Where(r => r.CheckDate >= q.FromDate.Value.Date);
        if (q.ToDate.HasValue)
            query = query.Where(r => r.CheckDate <= q.ToDate.Value.Date);

        var rows = await query.ToListAsync(ct);
        var overview = new DashboardOverviewDto
        {
            TotalSubmissions = rows.Count,
            PassSubmissions = rows.Count(x => x.TotalErrors == 0),
            FailedSubmissions = rows.Count(x => x.TotalErrors > 0),
            TotalErrors = rows.Sum(x => x.TotalErrors),
            ApprovedCount = rows.Count(x => x.IsApproved),
            PendingApprovalCount = rows.Count(x => !x.IsApproved),
        };

        var byChecklist = rows
            .GroupBy(x => new { x.ChecklistKey, x.ChecklistTitle })
            .Select(g => new DashboardChecklistRowDto
            {
                ChecklistKey = g.Key.ChecklistKey,
                ChecklistTitle = g.Key.ChecklistTitle,
                Submissions = g.Count(),
                TotalErrors = g.Sum(x => x.TotalErrors),
                PassSubmissions = g.Count(x => x.TotalErrors == 0),
                ApprovedCount = g.Count(x => x.IsApproved),
            })
            .OrderByDescending(x => x.Submissions)
            .ToList();

        var errorsByDate = rows
            .GroupBy(x => x.CheckDate.Date)
            .Select(g => new DashboardDateRowDto
            {
                Date = g.Key,
                Submissions = g.Count(),
                TotalErrors = g.Sum(x => x.TotalErrors),
            })
            .OrderBy(x => x.Date)
            .ToList();

        var topFailed = rows
            .SelectMany(x => x.Details)
            .Where(d => !d.Passed)
            .GroupBy(d => new { d.ItemKey, d.GroupTitle, d.Label })
            .Select(g => new DashboardTopFailedItemDto
            {
                ItemKey = g.Key.ItemKey,
                GroupTitle = g.Key.GroupTitle,
                Label = g.Key.Label,
                FailedCount = g.Count(),
            })
            .OrderByDescending(x => x.FailedCount)
            .Take(20)
            .ToList();

        var bySubmitter = rows
            .GroupBy(x => new { x.SubmitterName, x.SubmitterEmail })
            .Select(g => new DashboardSubmitterRowDto
            {
                SubmitterName = g.Key.SubmitterName,
                SubmitterEmail = g.Key.SubmitterEmail,
                Submissions = g.Count(),
                TotalErrors = g.Sum(x => x.TotalErrors),
                PassSubmissions = g.Count(x => x.TotalErrors == 0),
            })
            .OrderByDescending(x => x.Submissions)
            .ToList();

        var pending = rows
            .Where(x => !x.IsApproved)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Take(20)
            .Select(x => new DashboardPendingApprovalDto
            {
                Id = x.Id,
                ChecklistTitle = x.ChecklistTitle,
                SubmitterName = x.SubmitterName,
                CheckDate = x.CheckDate,
                TotalErrors = x.TotalErrors,
                ApprovalLink = BuildApprovalLink(x.ApprovalToken),
            })
            .ToList();

        return new DashboardResponse
        {
            Overview = overview,
            ByChecklist = byChecklist,
            ErrorsByDate = errorsByDate,
            TopFailedItems = topFailed,
            BySubmitter = bySubmitter,
            PendingApprovals = pending,
        };
    }

    public async Task<CompletionStatusResponse> GetCompletionStatusAsync(CompletionStatusQuery q, CancellationToken ct)
    {
        var targetDate = DateTime.SpecifyKind((q.Date ?? DateTime.Today).Date, DateTimeKind.Unspecified);
        var counts = await db.ChecklistResults
            .AsNoTracking()
            .Where(r => r.CheckDate == targetDate)
            .GroupBy(r => r.ChecklistKey)
            .Select(g => new { ChecklistKey = g.Key, CompletedCount = g.Count() })
            .ToDictionaryAsync(x => x.ChecklistKey, x => x.CompletedCount, StringComparer.OrdinalIgnoreCase, ct);

        var items = ChecklistCatalog.All
            .Select(c =>
            {
                var completedCount = counts.TryGetValue(c.Key, out var count) ? count : 0;
                return new ChecklistCompletionStatusDto
                {
                    ChecklistKey = c.Key,
                    IsCompletedToday = completedCount > 0,
                    CompletedCount = completedCount,
                };
            })
            .ToList();

        return new CompletionStatusResponse
        {
            Date = targetDate,
            Items = items,
        };
    }

    public async Task<DailyStatusResponse> GetDailyStatusAsync(DailyStatusQuery q, CancellationToken ct)
    {
        var fromDate = DateTime.SpecifyKind(q.FromDate.Date, DateTimeKind.Unspecified);
        var toDate = DateTime.SpecifyKind(q.ToDate.Date, DateTimeKind.Unspecified);
        if (toDate < fromDate)
            throw new InvalidOperationException("Khoảng ngày không hợp lệ.");

        var existing = await db.ChecklistResults
            .AsNoTracking()
            .Where(r => r.CheckDate >= fromDate && r.CheckDate <= toDate)
            .GroupBy(r => new { r.CheckDate, r.ChecklistKey })
            .Select(g => new
            {
                g.Key.CheckDate,
                g.Key.ChecklistKey,
                CompletedCount = g.Count(),
            })
            .ToListAsync(ct);

        var map = existing.ToDictionary(
            x => $"{x.CheckDate:yyyy-MM-dd}|{x.ChecklistKey}",
            x => x.CompletedCount,
            StringComparer.OrdinalIgnoreCase);
        var weeklyCountMap = existing
            .GroupBy(x => new { WeekStart = StartOfWeek(x.CheckDate), x.ChecklistKey })
            .ToDictionary(
                g => $"{g.Key.WeekStart:yyyy-MM-dd}|{g.Key.ChecklistKey}",
                g => g.Sum(x => x.CompletedCount),
                StringComparer.OrdinalIgnoreCase);

        var days = new List<DailyStatusRowDto>();
        for (var d = fromDate.Date; d <= toDate.Date; d = d.AddDays(1))
        {
            var checklistRows = ChecklistCatalog.All
                .Select(c =>
                {
                    var key = $"{d:yyyy-MM-dd}|{c.Key}";
                    var count = map.TryGetValue(key, out var completedCount) ? completedCount : 0;
                    var status = ResolveDailyStatus(c.Key, d, completedCount, weeklyCountMap);
                    return new DailyStatusChecklistDto
                    {
                        ChecklistKey = c.Key,
                        ChecklistTitle = c.Title,
                        IsChecked = count > 0,
                        CompletedCount = count,
                        Status = status,
                    };
                })
                .ToList();

            days.Add(new DailyStatusRowDto
            {
                CheckDate = d,
                Checklists = checklistRows,
            });
        }

        return new DailyStatusResponse
        {
            Items = days,
        };
    }

    private static string ResolveDailyStatus(
        string checklistKey,
        DateTime day,
        int completedCountForDay,
        IReadOnlyDictionary<string, int> weeklyCountMap)
    {
        if (completedCountForDay > 0)
            return "checked";

        // Khu A: 1 tuần 1 lần, không cố định ngày.
        if (string.Equals(checklistKey, "cong-khu-a", StringComparison.OrdinalIgnoreCase))
        {
            var weekKey = $"{StartOfWeek(day):yyyy-MM-dd}|{checklistKey}";
            var weekCount = weeklyCountMap.TryGetValue(weekKey, out var c) ? c : 0;
            return weekCount > 0 ? "weekly_done" : "weekly_pending";
        }

        // Khu B: tuần 2 lần vào Thứ 3 và Thứ 5.
        if (string.Equals(checklistKey, "cong-khu-b", StringComparison.OrdinalIgnoreCase))
            return day.DayOfWeek is DayOfWeek.Tuesday or DayOfWeek.Thursday ? "missing_required" : "not_required";

        // Daily checklist (phòng server): yêu cầu mỗi ngày.
        return "missing_required";
    }

    private static DateTime StartOfWeek(DateTime day)
    {
        var delta = ((int)day.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
        return day.Date.AddDays(-delta);
    }

    public async Task<(byte[] Content, string FileName)> GetPdfAsync(Guid resultId, CancellationToken ct)
    {
        var result = await db.ChecklistResults
            .AsNoTracking()
            .Include(r => r.Details)
            .FirstOrDefaultAsync(r => r.Id == resultId, ct);

        if (result == null)
            throw new InvalidOperationException("Không tìm thấy bản checklist.");

        var bytes = pdfReportService.Generate(result);
        var fileName = $"checklist-{result.ChecklistKey}-{result.CheckDate:yyyyMMdd}.pdf";
        return (bytes, fileName);
    }

    public async Task ResendEmailsAsync(Guid resultId, CancellationToken ct)
    {
        var result = await db.ChecklistResults
            .Include(r => r.Details)
            .FirstOrDefaultAsync(r => r.Id == resultId, ct);

        if (result == null)
            throw new InvalidOperationException("Không tìm thấy bản checklist để gửi lại mail.");

        var failures = result.Details.Where(d => !d.Passed).ToList();
        await SendSubmitEmailsAsync(result, failures, ct);
    }

    private HistoryRowDto MapRow(ChecklistResult r) =>
        BuildHistoryRow(r);

    private HistoryRowDto BuildHistoryRow(ChecklistResult r)
    {
        var def = ChecklistCatalog.Find(r.ChecklistKey);
        var orderByItemKey = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        if (def != null)
        {
            var idx = 0;
            foreach (var g in def.Groups)
            {
                foreach (var it in g.Items)
                {
                    orderByItemKey[it.Key] = idx++;
                }
            }
        }

        var details = r.Details
            .OrderBy(d => orderByItemKey.TryGetValue(d.ItemKey, out var i) ? i : int.MaxValue)
            .ThenBy(d => d.GroupTitle)
            .ThenBy(d => d.Label)
            .Select(d => new HistoryDetailDto
            {
                ItemKey = d.ItemKey,
                GroupTitle = d.GroupTitle,
                Label = d.Label,
                Standard = d.Standard,
                Passed = d.Passed,
                Note = d.Note,
            }).ToList();

        return new HistoryRowDto
        {
            Id = r.Id,
            ChecklistKey = r.ChecklistKey,
            ChecklistTitle = r.ChecklistTitle,
            SubmitterName = r.SubmitterName,
            SubmitterEmail = r.SubmitterEmail,
            CheckDate = r.CheckDate,
            TotalErrors = r.TotalErrors,
            CreatedAtUtc = r.CreatedAtUtc,
            IsApproved = r.IsApproved,
            ApprovedAtUtc = r.ApprovedAtUtc,
            ApprovalLink = BuildApprovalLink(r.ApprovalToken),
            Details = details,
        };
    }

    public async Task<ApprovalViewModel> ApproveByTokenAsync(string token, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(token))
            return new ApprovalViewModel
            {
                Success = false,
                Message = "Token duyệt không hợp lệ.",
                ChecklistTitle = "",
                SubmitterName = "",
                ApproverName = "Nguyễn Hoàng Bảo Trung",
                ApprovedAtText = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Gmt7).ToString("dd/MM/yyyy HH:mm"),
                TotalItems = 0,
                FailedItems = 0,
                ViewDetailUrl = BuildSpaUrl("/history"),
                ListUrl = BuildSpaUrl("/history"),
                ApproveAnotherUrl = BuildSpaUrl("/"),
            };

        var normalized = token.Trim();
        var result = await db.ChecklistResults
            .Include(r => r.Details)
            .FirstOrDefaultAsync(r => r.ApprovalToken == normalized, ct);
        if (result == null)
            return new ApprovalViewModel
            {
                Success = false,
                Message = "Không tìm thấy checklist cần duyệt.",
                ChecklistTitle = "",
                SubmitterName = "",
                ApproverName = "Nguyễn Hoàng Bảo Trung",
                ApprovedAtText = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Gmt7).ToString("dd/MM/yyyy HH:mm"),
                TotalItems = 0,
                FailedItems = 0,
                ViewDetailUrl = BuildSpaUrl("/history"),
                ListUrl = BuildSpaUrl("/history"),
                ApproveAnotherUrl = BuildSpaUrl("/"),
            };

        if (result.IsApproved)
            return new ApprovalViewModel
            {
                Success = true,
                Message = $"Checklist đã được duyệt lúc {ToGmt7(result.ApprovedAtUtc):dd/MM/yyyy HH:mm}.",
                ChecklistTitle = result.ChecklistTitle,
                SubmitterName = result.SubmitterName,
                ApproverName = "Nguyễn Hoàng Bảo Trung",
                ApprovedAtText = $"{ToGmt7(result.ApprovedAtUtc):dd/MM/yyyy HH:mm}",
                TotalItems = result.Details.Count,
                FailedItems = result.TotalErrors,
                ViewDetailUrl = BuildSpaUrl("/history"),
                ListUrl = BuildSpaUrl("/history"),
                ApproveAnotherUrl = BuildSpaUrl("/"),
            };

        result.IsApproved = true;
        result.ApprovedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);

        return new ApprovalViewModel
        {
            Success = true,
            Message = $"Đã duyệt checklist {result.ChecklistTitle} của {result.SubmitterName}.",
            ChecklistTitle = result.ChecklistTitle,
            SubmitterName = result.SubmitterName,
            ApproverName = "Nguyễn Hoàng Bảo Trung",
            ApprovedAtText = $"{ToGmt7(result.ApprovedAtUtc):dd/MM/yyyy HH:mm}",
            TotalItems = result.Details.Count,
            FailedItems = result.TotalErrors,
            ViewDetailUrl = BuildSpaUrl("/history"),
            ListUrl = BuildSpaUrl("/history"),
            ApproveAnotherUrl = BuildSpaUrl("/"),
        };
    }

    private string BuildApprovalLink(string token)
    {
        var baseUrl = config["PublicBaseUrl"]?.TrimEnd('/') ?? "http://localhost:5255";
        return $"{baseUrl}/api/checklist/approve?token={token}";
    }

    private string BuildSpaUrl(string path)
    {
        var baseUrl = config["SpaOrigin"]?.TrimEnd('/') ?? "http://localhost:5173";
        return $"{baseUrl}{path}";
    }

    private static DateTime? ToGmt7(DateTime? utc) =>
        utc.HasValue ? TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc.Value, DateTimeKind.Utc), Gmt7) : null;
}

public sealed class ApprovalViewModel
{
    public required bool Success { get; init; }
    public required string Message { get; init; }
    public required string ChecklistTitle { get; init; }
    public required string SubmitterName { get; init; }
    public required string ApproverName { get; init; }
    public required string ApprovedAtText { get; init; }
    public required int TotalItems { get; init; }
    public required int FailedItems { get; init; }
    public required string ViewDetailUrl { get; init; }
    public required string ListUrl { get; init; }
    public required string ApproveAnotherUrl { get; init; }
}
