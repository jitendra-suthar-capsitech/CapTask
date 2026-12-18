using CapTask.Server.Data;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace CapTask.Server.Services
{
    public interface IEmailService
    {
        Task<APIResponse> SendEmailAsync(string toEmail, string subject, string htmlBody, string? plainTextBody = null, CancellationToken ct = default);
    }

    public class EmailService(ISendGridClient sendGridClient, IConfiguration config) : IEmailService
    {
        public async Task<APIResponse> SendEmailAsync(string toMail, string subject, string htmlBody, string? plainTextBody = null, CancellationToken ct = default)
        {
            var fromMail = config["SendGrid:FromEmail"];
            var fromName = config["SendGrid:FromName"];

            if (fromMail is null)
                return APIResponse.Fail("from mail not provided");

            var fromAddress = new EmailAddress(fromMail, fromName);
            var toMailAddress = new EmailAddress(toMail);

            var sandboxMode = config.GetValue("SendGrid:SandboxMode", false);
            var message = MailHelper.CreateSingleEmail(fromAddress, toMailAddress, subject, plainTextBody, htmlBody);

            if (sandboxMode)
            {
                message.MailSettings = new MailSettings
                {
                    SandboxMode = new SandboxMode { Enable = true }
                };
            }

            var response = await sendGridClient.SendEmailAsync(message, ct);

            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Body.ReadAsStringAsync(ct);
                return APIResponse.Fail(errorBody, (int)response.StatusCode);
            }

            return APIResponse.Ok("Email sent successfully", (int)response.StatusCode);
        }
    }
}
