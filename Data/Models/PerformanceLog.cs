using System;
using System.Collections.Generic;

namespace FittingManagerAPI.Data.Models;

public partial class PerformanceLog
{
    public long LogId { get; set; }

    public string RequestPath { get; set; } = null!;

    public string RequestMethod { get; set; } = null!;

    public int StatusCode { get; set; }

    public long ResponseTimeMs { get; set; }

    public DateTime Timestamp { get; set; }
}
