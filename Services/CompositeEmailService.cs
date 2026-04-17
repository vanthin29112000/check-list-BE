using System.Net;
using System.Net.Mail;
using ChecklistApi.Options;
using Microsoft.Extensions.Options;

namespace ChecklistApi.Services;

/// <summary>Gửi SMTP nếu cấu hình; luôn ghi log nội dung email.</summary>
public sealed class CompositeEmailService(
    IOptions<SmtpOptions> smtpOptions,
    ILogger<CompositeEmailService> log) : IEmailService
{
    public async Task SendAsync(string to, string subject, string body,
        IReadOnlyList<EmailAttachment>? attachments = null,
        CancellationToken ct = default)
    {
        log.LogInformation("[EMAIL] To={To} Subject={Subject}\n{Body}", to, subject, body);

        var smtp = smtpOptions.Value;
        if (string.IsNullOrWhiteSpace(smtp.Host))
            return;

        var fromRaw = string.IsNullOrWhiteSpace(smtp.From) ? smtp.User : smtp.From;
        var fromAddress = NormalizeFromAddress(fromRaw, smtp.User);
        using var message = new MailMessage(fromAddress, to, subject, body)
        {
            IsBodyHtml = false,
        };
        if (attachments is { Count: > 0 })
        {
            foreach (var file in attachments)
            {
                var ms = new MemoryStream(file.Content);
                var attachment = new Attachment(ms, file.FileName, file.ContentType);
                message.Attachments.Add(attachment);
            }
        }

        using var client = new SmtpClient(smtp.Host, smtp.Port)
        {
            EnableSsl = smtp.UseSsl,
        };

        if (!string.IsNullOrEmpty(smtp.User))
            client.Credentials = new NetworkCredential(smtp.User, (smtp.Password ?? "").Replace(" ", ""));

        await client.SendMailAsync(message, ct);
    }

    private static string NormalizeFromAddress(string? from, string? fallbackUser)
    {
        if (!string.IsNullOrWhiteSpace(from))
        {
            try
            {
                return new MailAddress(from).Address;
            }
            catch
            {
                // fallback below
            }
        }

        if (!string.IsNullOrWhiteSpace(fallbackUser))
            return new MailAddress(fallbackUser).Address;

        throw new FormatException("Smtp.From hoặc Smtp.User phải là email hợp lệ.");
    }
}
