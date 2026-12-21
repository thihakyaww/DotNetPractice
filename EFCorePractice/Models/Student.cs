using System;
using System.Collections.Generic;

namespace EFCorePractice.Models;

public partial class Student
{
    public int StudentId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public DateOnly DateOfBirth { get; set; }
}
