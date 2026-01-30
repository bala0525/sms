using System.Net;
using System.Net.Mail;
using static HotChocolate.ErrorCodes;

public class EmailService
{
    private readonly IConfiguration _config;

    public EmailService(IConfiguration config)
    {
        _config = config;
    }

    public async Task SendEmailAsync(string toEmail, string subject, string body)
    {
        var Server = _config["EmailSettings:Server"];
        var port = int.Parse(_config["EmailSettings:Port"]);
        var username = _config["EmailSettings:Username"];
        var password = _config["EmailSettings:Password"];

        var smtp = new SmtpClient(Server)
        {
            Port = port,
            Credentials = new NetworkCredential(username, password),
            EnableSsl = true
        };

        var message = new MailMessage(username, toEmail, subject, body)
        {
            IsBodyHtml = true
        };

        await smtp.SendMailAsync(message);
    }
}
