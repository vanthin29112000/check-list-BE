namespace ChecklistApi.Services;

public interface IEmailService
{
    Task SendAsync(string to, string subject, string body,
        IReadOnlyList<EmailAttachment>? attachments = null,
        CancellationToken ct = default);
}

public sealed record EmailAttachment(string FileName, byte[] Content, string ContentType);
