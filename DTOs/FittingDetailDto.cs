namespace FittingManagerAPI.DTOs
{
    public class FittingDetailDto
    {
        public string QrCode { get; set; } = string.Empty;
        public string VendorName { get; set; } = string.Empty;
        public string LotNumber { get; set; } = string.Empty;
        public DateOnly SupplyDate { get; set; }
        public DateOnly WarrantyExpiryDate { get; set; }
        public string CurrentStatus { get; set; } = string.Empty;
        public List<InspectionDto> InspectionHistory { get; set; } = new();
    }
}