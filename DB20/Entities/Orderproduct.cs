using System;
using System.Collections.Generic;

namespace DB20.Entities;

public partial class Orderproduct
{
    public int IdOrderProduct { get; set; }

    public int? Order { get; set; }

    public int? Product { get; set; }

    public int? Count { get; set; }

    public virtual Order? OrderNavigation { get; set; }

    public virtual Product? ProductNavigation { get; set; }
}
