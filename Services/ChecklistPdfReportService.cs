using ChecklistApi.Models.Entities;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ChecklistApi.Services;

public sealed class ChecklistPdfReportService : IChecklistPdfReportService
{
    private const string ManagerName = "Nguyễn Hoàng Bảo Trung";
    private static readonly TimeZoneInfo Gmt7 = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");

    public byte[] Generate(ChecklistResult result)
    {
        var byGroup = result.Details
            .GroupBy(x => x.GroupTitle)
            .OrderBy(g => g.Key)
            .ToList();

        var doc = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(20);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Content().Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Column(left =>
                        {
                            left.Item().AlignCenter().Text("TRUNG TÂM QUẢN LÝ KÝ TÚC XÁ").Bold();
                            left.Item().AlignCenter().Text("PHÒNG CTSV-CĐS").Bold();
                            left.Item().PaddingTop(6).AlignCenter().Text("Số:      /CL-CNTTDL");
                        });
                        row.RelativeItem().Column(right =>
                        {
                            right.Item().AlignCenter().Text("CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM").Bold();
                            right.Item().AlignCenter().Text("Độc lập - Tự do - Hạnh phúc").Bold();
                            var created = TimeZoneInfo.ConvertTimeFromUtc(result.CreatedAtUtc, Gmt7);
                            right.Item().PaddingTop(6).AlignCenter()
                                .Text($"Thành phố Hồ Chí Minh, ngày {created:dd} tháng {created:MM} năm {created:yyyy}")
                                .Italic();
                        });
                    });

                    col.Item().PaddingTop(8).LineHorizontal(1);
                    col.Item().PaddingTop(6).AlignCenter().Text(result.ChecklistTitle.ToUpperInvariant()).Bold().FontSize(13);
                    col.Item().PaddingTop(4).Text($"Người check: {result.SubmitterName} ({result.SubmitterEmail})");
                    col.Item().Text($"Ngày kiểm tra: {result.CheckDate:dd/MM/yyyy}");
                    col.Item().Text($"Ngày gửi: {TimeZoneInfo.ConvertTimeFromUtc(result.CreatedAtUtc, Gmt7):dd/MM/yyyy HH:mm} (GMT+7)");
                    col.Item().Text($"Tổng lỗi: {result.TotalErrors}").Bold();
                    col.Item().PaddingTop(10);
                    foreach (var group in byGroup)
                    {
                        col.Item().Text(group.Key).Bold().FontSize(11);
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.RelativeColumn(2.3f);
                                c.RelativeColumn(3f);
                                c.RelativeColumn(1.2f);
                                c.RelativeColumn(2f);
                            });

                            HeaderCell(table, "Thiết bị / hệ thống");
                            HeaderCell(table, "Tiêu chuẩn");
                            HeaderCell(table, "Kiểm tra");
                            HeaderCell(table, "Ghi chú");

                            foreach (var item in group.OrderBy(x => x.Label))
                            {
                                BodyCell(table, item.Label);
                                BodyCell(table, item.Standard);
                                BodyCell(table, item.Passed ? "Đạt" : "Không đạt", item.Passed ? Colors.Green.Darken2 : Colors.Red.Darken2);
                                BodyCell(table, item.Note ?? "");
                            }
                        });
                        col.Item().PaddingBottom(8);
                    }

                    col.Item().LineHorizontal(1);
                    col.Item().PaddingTop(8).Row(row =>
                    {
                        row.RelativeItem().AlignCenter().Column(left =>
                        {
                            left.Item().Text("NGƯỜI KIỂM TRA").Bold();
                            left.Item().PaddingTop(40).Text(result.SubmitterName).Bold();
                        });

                        row.RelativeItem().AlignCenter().Column(right =>
                        {
                            right.Item().Text("QUẢN LÝ ĐƠN VỊ").Bold();
                            if (result.IsApproved)
                            {
                                right.Item().PaddingTop(10).AlignCenter().Border(2).BorderColor(Colors.Red.Darken2)
                                    .PaddingVertical(6).PaddingHorizontal(10)
                                    .Text($"ĐÃ DUYỆT\n{ToGmt7(result.ApprovedAtUtc):dd/MM/yyyy HH:mm}")
                                    .FontColor(Colors.Red.Darken2).Bold();
                            }
                            right.Item().PaddingTop(result.IsApproved ? 8 : 40).Text(ManagerName).Bold();
                        });
                    });
                });
            });
        });

        return doc.GeneratePdf();
    }

    private static void HeaderCell(TableDescriptor table, string text)
    {
        table.Cell().Background("#E6E6E6").Border(1).Padding(4).Text(text).Bold();
    }

    private static void BodyCell(TableDescriptor table, string text, string? color = null)
    {
        var cell = table.Cell().Border(1).Padding(4).Text(text);
        if (!string.IsNullOrWhiteSpace(color))
            cell.FontColor(color);
    }

    private static DateTime? ToGmt7(DateTime? utc) =>
        utc.HasValue ? TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc.Value, DateTimeKind.Utc), Gmt7) : null;
}
