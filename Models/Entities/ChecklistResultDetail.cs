namespace ChecklistApi.Models.Entities;

public class ChecklistResultDetail
{
    public Guid Id { get; set; }
    public Guid ChecklistResultId { get; set; }
    public ChecklistResult ChecklistResult { get; set; } = null!;

    public string ItemKey { get; set; } = "";
    public string GroupTitle { get; set; } = "";
    public string Label { get; set; } = "";
    public string Standard { get; set; } = "";
    /// <summary>True = Đạt, False = Không (tính lỗi).</summary>
    public bool Passed { get; set; }
    public string? Note { get; set; }
}
