using System;
using System.Collections.Generic;

namespace Dash.Models;

public partial class User
{
    public int IdUser { get; set; }

    public string Name { get; set; } = null!;

    public string Password { get; set; } = null!;
}
