namespace CoreMvcUserManagementAppTaskUsingEF.Models
{
    public class UserRegistrationModel
    {
        public int UserId { get; set; }
        public string? UserName { get; set; } 
        public string? Gender { get; set; }

        public DateTime BirthDate { get; set; }

        public string EmailAddress { get; set; } = null!;

        public string MobileNumber { get; set; } = null!;

        public string ProfilePhoto { get; set; }

        public string ResetToken { get; set; }
        public DateTime? TokenExpiry { get; set; }
    }
}
