namespace CoreMvcUserManagementAppTaskUsingEF.Models
{
    public class ChangePasswordModel
    {
        public int UserId { get; set; }
        public string EmailAddress { get; set; }
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmPassword { get; set; }
    }
}
