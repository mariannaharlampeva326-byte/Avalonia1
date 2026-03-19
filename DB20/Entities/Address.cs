using System;
using System.Collections.Generic;

namespace DB20.Entities;

public partial class Address
{
    public int IdAddress { get; set; }

    public int? Index { get; set; }

    public string? City { get; set; }

    public string? Street { get; set; }

    public int? Apartment { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
