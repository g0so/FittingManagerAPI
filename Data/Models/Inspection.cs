using System;
using System.Collections.Generic;

namespace FittingManagerAPI.Data.Models;

public partial class Inspection
{
    public int InspectionId { get; set; }

    public int FittingId { get; set; }

    public DateTime InspectionDate { get; set; }

    public string InspectorName { get; set; } = null!;

    public string Result { get; set; } = null!;

    public string? Notes { get; set; }

    public virtual Fitting Fitting { get; set; } = null!;
}
