namespace CoreMvcUserManagementAppTaskUsingEF.Models
{
    public class ResetPasswordModel
    {
        public string EmailAddress { get; set; }
        public string Token { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmPassword { get; set; }
    }
}
