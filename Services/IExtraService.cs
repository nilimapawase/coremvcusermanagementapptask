using CoreMvcUserManagementAppTaskUsingEF.Models;

namespace CoreMvcUserManagementAppTaskUsingEF.Services
{
    public interface IExtraService
    {
        string GeneratePassword(int size);

        string GenerateOTP(int size);

        string SendMail(EmailModel email);
    }
}
