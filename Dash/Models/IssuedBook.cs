using System;
using System.Collections.Generic;

namespace Dash.Models;

public partial class IssuedBook
{
    public int IssueId { get; set; }

    public int BookId { get; set; }

    public int LibrarianId { get; set; }

    public int StudentId { get; set; }

    public DateTime IssueDate { get; set; }

    public virtual Book Book { get; set; } = null!;

    public virtual Librarian Librarian { get; set; } = null!;

    public virtual Student Student { get; set; } = null!;
}
