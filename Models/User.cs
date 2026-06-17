using System;
using System.Collections.Generic;

namespace OOOODAA.Models;

public partial class User
{
    public int IdUsers { get; set; }

    public string? UserRole { get; set; }

    public string? FullName { get; set; }

    public string? UserLogin { get; set; }

    public string? UserPassword { get; set; }
}
