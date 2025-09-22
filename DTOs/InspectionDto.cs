namespace FittingManagerAPI.DTOs
{
    public class InspectionDto
    {
        public DateTime InspectionDate { get; set; }
        public string InspectorName { get; set; } = string.Empty;
        public string Result { get; set; } = string.Empty;
        public string? Notes { get; set; }
    }
}