namespace ChecklistApi.Models.Entities;

public class ChecklistResult
{
    public Guid Id { get; set; }
    public string ChecklistKey { get; set; } = "";
    public string ChecklistTitle { get; set; } = "";
    public string SubmitterName { get; set; } = "";
    public string SubmitterEmail { get; set; } = "";
    /// <summary>Ngày kiểm tra (chỉ phần ngày, theo local khi submit).</summary>
    public DateTime CheckDate { get; set; }
    public int TotalErrors { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public string ApprovalToken { get; set; } = "";
    public bool IsApproved { get; set; }
    public DateTime? ApprovedAtUtc { get; set; }

    public List<ChecklistResultDetail> Details { get; set; } = [];
}
