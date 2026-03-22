// envio de correos via smtp
using System.Net;
using System.Net.Mail;

namespace PruebaUpscale.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;

    // para resolver la ruta del template
    private readonly IWebHostEnvironment _env;

    public EmailService(IConfiguration config, IWebHostEnvironment env)
    {
        _config = config;
        _env    = env;
    }

    // notifica al usuario que su cuenta fue bloqueada
    public async Task SendAccountBlockedAsync(string to, string nombre)
    {
        var html = await LoadTemplateAsync("AccountBlocked.html");
        html = html.Replace("{{nombre}}", nombre);

        await SendAsync(to, "Tu cuenta ha sido bloqueada temporalmente - CEPLAN", html);
    }

    // carga el template html desde Views/Emails/
    private async Task<string> LoadTemplateAsync(string fileName)
    {
        var path = Path.Combine(_env.ContentRootPath, "Views", "Emails", fileName);
        return await File.ReadAllTextAsync(path);
    }

    // envia el correo
    private async Task SendAsync(string to, string subject, string htmlBody)
    {
        var host     = _config["Smtp:Host"]!;
        var port     = int.Parse(_config["Smtp:Port"]!);
        var user     = _config["Smtp:User"]!;
        var pass     = _config["Smtp:Password"]!;
        var from     = _config["Smtp:From"]!;
        var fromName = _config["Smtp:FromName"]!;

        using var client = new SmtpClient(host, port)
        {
            EnableSsl   = true,
            Credentials = new NetworkCredential(user, pass)
        };

        using var message = new MailMessage
        {
            From       = new MailAddress(from, fromName),
            Subject    = subject,
            Body       = htmlBody,
            IsBodyHtml = true
        };
        message.To.Add(to);

        await client.SendMailAsync(message);
    }
}
