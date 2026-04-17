using System.Text.Json.Serialization;

namespace ChecklistApi.Dto;

public sealed class ChecklistDefinitionsResponse
{
    public required IReadOnlyList<ChecklistDefinitionDto> Checklists { get; init; }
}

public sealed class ChecklistDefinitionDto
{
    public required string Key { get; init; }
    public required string Title { get; init; }
    public required IReadOnlyList<ChecklistGroupDto> Groups { get; init; }
}

public sealed class ChecklistGroupDto
{
    public required string Title { get; init; }
    public required IReadOnlyList<ChecklistItemDto> Items { get; init; }
}

public sealed class ChecklistItemDto
{
    public required string Key { get; init; }
    public required string Label { get; init; }
    public required string Standard { get; init; }
    public required string Type { get; init; }
    public IReadOnlyList<ChecklistSubcheckDto>? Subchecks { get; init; }
}

public sealed class ChecklistSubcheckDto
{
    public required string Key { get; init; }
    public required string Label { get; init; }
}

public sealed class SubmitChecklistRequest
{
    public required string ChecklistKey { get; init; }
    public required string SubmitterName { get; init; }
    public required string SubmitterEmail { get; init; }
    /// <summary>yyyy-MM-dd</summary>
    public required DateTime CheckDate { get; init; }
    public required IReadOnlyList<ItemResponseDto> Responses { get; init; }
}

public sealed class ItemResponseDto
{
    public required string ItemKey { get; init; }
    /// <summary>True = Đạt, False = Không (lỗi).</summary>
    public required bool Passed { get; init; }
    public string? Note { get; init; }
    /// <summary>Kết quả từng mục kiểm tra ổ đĩa / mục con (bắt buộc nếu định nghĩa có Subchecks).</summary>
    public IReadOnlyList<SubcheckResponseDto>? Subchecks { get; init; }
}

public sealed class SubcheckResponseDto
{
    public required string Key { get; init; }
    public required bool Passed { get; init; }
}

public sealed class SubmitChecklistResponse
{
    public required Guid ResultId { get; init; }
    public required int TotalErrors { get; init; }
    public required IReadOnlyList<string> FailureLabels { get; init; }
    public required string ApprovalLink { get; init; }
}

public sealed class HistoryQuery
{
    [JsonPropertyName("checklistKey")]
    public string? ChecklistKey { get; init; }
    /// <summary>yyyy-MM-dd</summary>
    [JsonPropertyName("checkDate")]
    public DateTime? CheckDate { get; init; }

    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}

public sealed class HistoryResponse
{
    public required int Total { get; init; }
    public required IReadOnlyList<HistoryRowDto> Items { get; init; }
}

public sealed class HistoryRowDto
{
    public required Guid Id { get; init; }
    public required string ChecklistKey { get; init; }
    public required string ChecklistTitle { get; init; }
    public required string SubmitterName { get; init; }
    public required string SubmitterEmail { get; init; }
    public required DateTime CheckDate { get; init; }
    public required int TotalErrors { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
    public required bool IsApproved { get; init; }
    public DateTime? ApprovedAtUtc { get; init; }
    public required string ApprovalLink { get; init; }
    public required IReadOnlyList<HistoryDetailDto> Details { get; init; }
}

public sealed class HistoryDetailDto
{
    public required string ItemKey { get; init; }
    public required string GroupTitle { get; init; }
    public required string Label { get; init; }
    public required string Standard { get; init; }
    public required bool Passed { get; init; }
    public string? Note { get; init; }
}

public sealed class DashboardQuery
{
    public string? ChecklistKey { get; init; }
    public DateTime? FromDate { get; init; }
    public DateTime? ToDate { get; init; }
}

public sealed class DashboardResponse
{
    public required DashboardOverviewDto Overview { get; init; }
    public required IReadOnlyList<DashboardChecklistRowDto> ByChecklist { get; init; }
    public required IReadOnlyList<DashboardDateRowDto> ErrorsByDate { get; init; }
    public required IReadOnlyList<DashboardTopFailedItemDto> TopFailedItems { get; init; }
    public required IReadOnlyList<DashboardSubmitterRowDto> BySubmitter { get; init; }
    public required IReadOnlyList<DashboardPendingApprovalDto> PendingApprovals { get; init; }
}

public sealed class DashboardOverviewDto
{
    public required int TotalSubmissions { get; init; }
    public required int PassSubmissions { get; init; }
    public required int FailedSubmissions { get; init; }
    public required int TotalErrors { get; init; }
    public required int ApprovedCount { get; init; }
    public required int PendingApprovalCount { get; init; }
}

public sealed class DashboardChecklistRowDto
{
    public required string ChecklistKey { get; init; }
    public required string ChecklistTitle { get; init; }
    public required int Submissions { get; init; }
    public required int TotalErrors { get; init; }
    public required int PassSubmissions { get; init; }
    public required int ApprovedCount { get; init; }
}

public sealed class DashboardDateRowDto
{
    public required DateTime Date { get; init; }
    public required int Submissions { get; init; }
    public required int TotalErrors { get; init; }
}

public sealed class DashboardTopFailedItemDto
{
    public required string ItemKey { get; init; }
    public required string GroupTitle { get; init; }
    public required string Label { get; init; }
    public required int FailedCount { get; init; }
}

public sealed class DashboardSubmitterRowDto
{
    public required string SubmitterName { get; init; }
    public required string SubmitterEmail { get; init; }
    public required int Submissions { get; init; }
    public required int TotalErrors { get; init; }
    public required int PassSubmissions { get; init; }
}

public sealed class DashboardPendingApprovalDto
{
    public required Guid Id { get; init; }
    public required string ChecklistTitle { get; init; }
    public required string SubmitterName { get; init; }
    public required DateTime CheckDate { get; init; }
    public required int TotalErrors { get; init; }
    public required string ApprovalLink { get; init; }
}

public sealed class CompletionStatusQuery
{
    /// <summary>yyyy-MM-dd</summary>
    public DateTime? Date { get; init; }
}

public sealed class CompletionStatusResponse
{
    public required DateTime Date { get; init; }
    public required IReadOnlyList<ChecklistCompletionStatusDto> Items { get; init; }
}

public sealed class ChecklistCompletionStatusDto
{
    public required string ChecklistKey { get; init; }
    public required bool IsCompletedToday { get; init; }
    public required int CompletedCount { get; init; }
}

public sealed class DailyStatusQuery
{
    /// <summary>yyyy-MM-dd</summary>
    public DateTime FromDate { get; init; }
    /// <summary>yyyy-MM-dd</summary>
    public DateTime ToDate { get; init; }
}

public sealed class DailyStatusResponse
{
    public required IReadOnlyList<DailyStatusRowDto> Items { get; init; }
}

public sealed class DailyStatusRowDto
{
    public required DateTime CheckDate { get; init; }
    public required IReadOnlyList<DailyStatusChecklistDto> Checklists { get; init; }
}

public sealed class DailyStatusChecklistDto
{
    public required string ChecklistKey { get; init; }
    public required string ChecklistTitle { get; init; }
    public required bool IsChecked { get; init; }
    public required int CompletedCount { get; init; }
    public required string Status { get; init; }
}
