using ChecklistApi.Dto;
using ChecklistApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChecklistApi.Controllers;

[ApiController]
[Route("api/checklist")]
public sealed class ChecklistController(ChecklistWorkflowService workflow) : ControllerBase
{
    [HttpGet("definitions")]
    public ActionResult<ChecklistDefinitionsResponse> Definitions() =>
        Ok(workflow.GetDefinitions());

    [HttpPost("submit")]
    public async Task<ActionResult<SubmitChecklistResponse>> Submit([FromBody] SubmitChecklistRequest req,
        CancellationToken ct)
    {
        try
        {
            var res = await workflow.SubmitAsync(req, ct);
            return Ok(res);
        }
        catch (InvalidOperationException ex)
        {
            if (ex.Message.Contains("Đã có bản ghi"))
                return Conflict(new { error = ex.Message });
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("history")]
    public async Task<ActionResult<HistoryResponse>> History([FromQuery] HistoryQuery query, CancellationToken ct) =>
        Ok(await workflow.GetHistoryAsync(query, ct));

    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardResponse>> Dashboard([FromQuery] DashboardQuery query, CancellationToken ct) =>
        Ok(await workflow.GetDashboardAsync(query, ct));

    [HttpGet("completion-status")]
    public async Task<ActionResult<CompletionStatusResponse>> CompletionStatus([FromQuery] CompletionStatusQuery query, CancellationToken ct) =>
        Ok(await workflow.GetCompletionStatusAsync(query, ct));

    [HttpGet("daily-status")]
    public async Task<ActionResult<DailyStatusResponse>> DailyStatus([FromQuery] DailyStatusQuery query, CancellationToken ct)
    {
        try
        {
            return Ok(await workflow.GetDailyStatusAsync(query, ct));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("{id:guid}/pdf")]
    public async Task<IActionResult> ExportPdf([FromRoute] Guid id, CancellationToken ct)
    {
        try
        {
            var (content, fileName) = await workflow.GetPdfAsync(id, ct);
            return File(content, "application/pdf", fileName);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    [HttpPost("{id:guid}/resend-email")]
    public async Task<IActionResult> ResendEmail([FromRoute] Guid id, CancellationToken ct)
    {
        try
        {
            await workflow.ResendEmailsAsync(id, ct);
            return Ok(new { message = "Đã gửi lại email checklist." });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    [HttpGet("approve")]
    public async Task<IActionResult> Approve([FromQuery] string token, CancellationToken ct)
    {
        var vm = await workflow.ApproveByTokenAsync(token, ct);
        var status = vm.Success ? "Duyệt checklist thành công" : "Không thể duyệt checklist";
        var statusIcon = vm.Success ? "✔" : "✖";
        var statusColor = vm.Success ? "#16a34a" : "#dc2626";
        var failedWarn = vm.FailedItems > 0
            ? $"""
               <div class="warn">
                 <strong>Lưu ý:</strong> Checklist có <b>{vm.FailedItems}</b> mục không đạt. Vui lòng xem chi tiết trước khi chốt xử lý.
               </div>
               """
            : "";
        var html = $$"""
                    <html>
                    <head>
                      <meta charset="utf-8" />
                      <meta name="viewport" content="width=device-width, initial-scale=1" />
                      <title>{{System.Net.WebUtility.HtmlEncode(status)}}</title>
                      <style>
                        * { box-sizing: border-box; }
                        body {
                          margin: 0;
                          font-family: Inter, Arial, sans-serif;
                          min-height: 100vh;
                          display: flex;
                          align-items: center;
                          justify-content: center;
                          padding: 20px;
                          background: linear-gradient(180deg, #f0fdf4 0%, #ffffff 60%);
                        }
                        .card {
                          width: 100%;
                          max-width: 760px;
                          background: #fff;
                          border: 1px solid #dcfce7;
                          border-radius: 16px;
                          box-shadow: 0 10px 30px rgba(22, 163, 74, 0.08);
                          padding: 24px;
                        }
                        .head { display: flex; gap: 14px; align-items: center; }
                        .icon {
                          width: 44px; height: 44px; border-radius: 50%;
                          display:flex; align-items:center; justify-content:center;
                          font-size: 22px; color: #fff; background: {{statusColor}};
                          flex-shrink: 0;
                        }
                        .title { margin: 0; font-size: 28px; font-weight: 700; color: #111827; }
                        .sub { margin: 8px 0 0; color: #4b5563; }
                        .grid {
                          margin-top: 20px;
                          display: grid;
                          gap: 10px 18px;
                          grid-template-columns: repeat(auto-fit, minmax(220px, 1fr));
                        }
                        .item {
                          border: 1px solid #f3f4f6;
                          border-radius: 10px;
                          padding: 10px 12px;
                          background: #fafafa;
                        }
                        .k { font-size: 12px; color: #6b7280; margin-bottom: 4px; }
                        .v { font-size: 14px; color: #111827; font-weight: 600; }
                        .warn {
                          margin-top: 16px;
                          border: 1px solid #fdba74;
                          background: #fff7ed;
                          color: #9a3412;
                          border-radius: 10px;
                          padding: 10px 12px;
                        }
                      </style>
                    </head>
                    <body>
                      <main class="card">
                        <div class="head">
                          <div class="icon">{{statusIcon}}</div>
                          <div>
                            <h1 class="title">{{System.Net.WebUtility.HtmlEncode(status)}}</h1>
                            <p class="sub">{{System.Net.WebUtility.HtmlEncode(vm.Message)}}</p>
                          </div>
                        </div>

                        <section class="grid">
                          <div class="item"><div class="k">Checklist</div><div class="v">{{System.Net.WebUtility.HtmlEncode(vm.ChecklistTitle)}}</div></div>
                          <div class="item"><div class="k">Người nộp checklist</div><div class="v">{{System.Net.WebUtility.HtmlEncode(vm.SubmitterName)}}</div></div>
                          <div class="item"><div class="k">Người duyệt</div><div class="v">{{System.Net.WebUtility.HtmlEncode(vm.ApproverName)}}</div></div>
                          <div class="item"><div class="k">Thời gian duyệt</div><div class="v">{{System.Net.WebUtility.HtmlEncode(vm.ApprovedAtText)}}</div></div>
                          <div class="item"><div class="k">Tổng số hạng mục</div><div class="v">{{vm.TotalItems}}</div></div>
                          <div class="item"><div class="k">Số mục không đạt</div><div class="v">{{vm.FailedItems}}</div></div>
                        </section>

                        {{failedWarn}}

                      </main>
                    </body>
                    </html>
                    """;
        return Content(html, "text/html; charset=utf-8");
    }
}
