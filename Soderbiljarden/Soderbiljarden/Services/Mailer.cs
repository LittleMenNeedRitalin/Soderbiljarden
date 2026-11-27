using System.Net;
using System.Net.Mail;

namespace Soderbiljarden.Services;

/// <summary>Skickar mejl via SMTP. Utan Smtp:Host loggas mejlet bara (praktiskt vid utveckling).</summary>
public class Mailer(IConfiguration cfg, ILogger<Mailer> log)
{
    public async Task SendAsync(string subject, string body, string replyTo)
    {
        var host = cfg["Smtp:Host"];
        if (string.IsNullOrEmpty(host))
        {
            log.LogInformation("MAIL (SMTP ej konfigurerat)\n{Subject}\n{Body}", subject, body);
            return;
        }

        using var msg = new MailMessage(cfg["Smtp:From"]!, cfg["Smtp:To"] ?? "info@soderbiljarden.se", subject, body);
        try { msg.ReplyToList.Add(new MailAddress(replyTo)); } catch (FormatException) { }
        using var smtp = new SmtpClient(host, cfg.GetValue("Smtp:Port", 587))
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(cfg["Smtp:User"], cfg["Smtp:Password"]),
        };
        await smtp.SendMailAsync(msg);
    }
}
