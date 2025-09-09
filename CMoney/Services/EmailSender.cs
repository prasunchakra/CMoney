using Microsoft.AspNetCore.Identity.UI.Services;

namespace CMoney.Services;

public class EmailSender : IEmailSender
{
    private readonly ILogger<EmailSender> _logger;

    public EmailSender(ILogger<EmailSender> logger)
    {
        _logger = logger;
    }

    public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        // For now, just log the email (in production, implement actual email sending)
        _logger.LogInformation("Email to {Email}: {Subject} - {Message}", email, subject, htmlMessage);
        await Task.CompletedTask;
    }
}
