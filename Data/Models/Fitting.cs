using System;
using System.Collections.Generic;

namespace FittingManagerAPI.Data.Models;

public partial class Fitting
{
    public int FittingId { get; set; }

    public string QrCode { get; set; } = null!;

    public int VendorId { get; set; }

    public string LotNumber { get; set; } = null!;

    public DateOnly SupplyDate { get; set; }

    public DateOnly WarrantyExpiryDate { get; set; }

    public string CurrentStatus { get; set; } = null!;

    public virtual ICollection<Inspection> Inspections { get; set; } = new List<Inspection>();

    public virtual Vendor Vendor { get; set; } = null!;
}
