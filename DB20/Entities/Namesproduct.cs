using System;
using System.Collections.Generic;

namespace DB20.Entities;

public partial class Namesproduct
{
    public int IdNameProduct { get; set; }

    public string? NameProduct { get; set; }

    public virtual Product IdNameProductNavigation { get; set; } = null!;
}
