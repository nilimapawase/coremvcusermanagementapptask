using CoreMvcUserManagementAppTaskUsingEF.Models;
using MailKit.Net.Smtp;
using MimeKit;

namespace CoreMvcUserManagementAppTaskUsingEF.Services
{
    public class ExtraService : IExtraService
    {
        public string GenerateOTP(int size)
        {
            string data = "0123456789";
            string otp = "";
            Random r = new Random();
            for (int i = 1; i <= size; i++)
            {
                int p = r.Next(0, data.Length - 1);//position of a number from string
                otp += data[p];//concat numbers into otp.
            }
            return otp;
        }

        public string GeneratePassword(int size)
        {
            string data = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789@#$!";
            string password = "";
            Random r = new Random();
            for (int i = 1; i <= size; i++)
            {
                int p = r.Next(0, data.Length - 1);//position of a character from string
                password += data[p];//concat character into password.
            }
            return password;

        }

        public string SendMail(EmailModel m)
        {
            //actual code program.cs and appsetting.json file changes so use fixed code of one sender and multiple receivers.
            MailboxAddress fromMail = new MailboxAddress("Nilima", "nilimapawase31@gmail.com");
            MailboxAddress toMail = new MailboxAddress(m.UserName, m.EmailAddress);

            MimeMessage message = new MimeMessage();
            message.From.Add(fromMail);
            message.To.Add(toMail);
            message.Subject = m.Subject;
            BodyBuilder body = new BodyBuilder();
            //body.TextBody = "This is a test mail.";
            body.HtmlBody = m.Message;
            //body.Attachments.Add(m.Attachment);
            message.Body = body.ToMessageBody();

            SmtpClient smtp = new SmtpClient();  //import from mail, not from system.net.mail
            smtp.Connect("smtp.gmail.com", 465, true);
            smtp.Authenticate("nilimapawase31@gmail.com", "mopzizzcqhxkdupa");

            smtp.Send(message);
            smtp.Disconnect(true);
            smtp.Dispose();
            return "Mail Sent Successfully";

        }
    }
}
