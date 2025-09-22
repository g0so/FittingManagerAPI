using System.ComponentModel.DataAnnotations;

namespace FittingManagerAPI.DTOs
{
    public class CreateInspectionDto
    {
        [Required]
        public string QrCode { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string InspectorName { get; set; } = string.Empty;
        
        [Required]
        public string Result { get; set; } = string.Empty; // e.g., "Pass", "Fail"
        
        public string? Notes { get; set; }
    }
}