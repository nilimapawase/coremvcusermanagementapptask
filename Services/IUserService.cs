using CoreMvcUserManagementAppTaskUsingEF.Models;

namespace CoreMvcUserManagementAppTaskUsingEF.Services
{
    public interface IUserService
    {
        UserRegistrationModel AddUser(UserRegistrationModel r);

        //UserRegistrationModel UserLogin(string EmailAddress, string Password);
        UserRegistrationModel UserLogin(UserLoginModel u);
        void ChangePassword(ChangePasswordModel c);


        UserRegistrationModel GetUserByEmail(string email);
        void SaveResetToken(string email, string token);
        UserRegistrationModel ValidateToken(string email, string token);
        void UpdatePassword(string email, string password);
    }
}
