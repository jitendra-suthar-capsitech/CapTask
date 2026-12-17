using CapTask.Server.Data;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace CapTask.Server.Services
{
    public interface IEmailServices
    {
        Task<APIResponse> SendEmailAsync(string toEmail, string subject, string body,string? plainTextBody);
    }
    public class EmailService(IConfiguration config) : IEmailServices
    {
        public async Task<APIResponse> SendEmailAsync(string toEmail, string subject, string body,string? plainTextBody)
        {
            var key = config["SendGrid:ApiKey"];
            var from = config["SendGrid:FromEmail"];
            var fromName = config["SendGrid:FromName"];

            var client = new SendGridClient(key);
            var fromAddress = new EmailAddress(from, fromName);

            var toEamilAddress = new EmailAddress(toEmail);

            return APIResponse.Ok();
        }
    }
}
