using ChecklistApi.Models.Entities;

namespace ChecklistApi.Services;

public interface IChecklistPdfReportService
{
    byte[] Generate(ChecklistResult result);
}
