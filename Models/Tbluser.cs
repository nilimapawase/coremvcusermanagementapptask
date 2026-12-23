using System;
using System.Collections.Generic;

namespace CoreMvcUserManagementAppTaskUsingEF.Models;

public partial class Tbluser
{
    public int UserId { get; set; }

    public string UserName { get; set; } = null!;

    public string? Gender { get; set; }

    public DateTime BirthDate { get; set; }

    public string EmailAddress { get; set; } = null!;

    public string MobileNumber { get; set; } = null!;

    public string? Password { get; set; }

    public string? ProfilePhoto { get; set; }

    public string? ResetToken { get; set; }

    public DateTime? TokenExpiry { get; set; }
}
