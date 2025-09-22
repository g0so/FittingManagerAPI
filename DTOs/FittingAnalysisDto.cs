using System;

namespace FittingManagerAPI.DTOs
{
    public class FittingAnalysisDto
    {
        public string QrCode { get; set; } = string.Empty;
        public string LotNumber { get; set; } = string.Empty;
        public string CurrentStatus { get; set; } = string.Empty;
        public DateOnly WarrantyExpiryDate { get; set; }
        public DateTime? LastInspectionDate { get; set; }
        public string AiSummary { get; set; } = string.Empty;
    }
}