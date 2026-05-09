using System;
using System.Collections.Generic;

namespace Dash.Models;

public partial class Student
{
    public int StudentId { get; set; }

    public string LastName { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string? MiddleName { get; set; }

    public string Class { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public virtual ICollection<IssuedBook> IssuedBooks { get; set; } = new List<IssuedBook>();
}
