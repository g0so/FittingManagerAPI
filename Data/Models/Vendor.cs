using System;
using System.Collections.Generic;

namespace FittingManagerAPI.Data.Models;

public partial class Vendor
{
    public int VendorId { get; set; }

    public string Name { get; set; } = null!;

    public string? ContactEmail { get; set; }

    public virtual ICollection<Fitting> Fittings { get; set; } = new List<Fitting>();
}
