using System.ComponentModel.DataAnnotations;

namespace ProductTrackingAPI.Models.DTOs
{
    public class AddTrackingStepRequest
    {
        [Required(ErrorMessage = "Product ID is required")]
        [StringLength(100, ErrorMessage = "Product ID cannot exceed 100 characters")]
        public string ProductId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Location is required")]
        [StringLength(200, ErrorMessage = "Location cannot exceed 200 characters")]
        public string Location { get; set; } = string.Empty;

        [Required(ErrorMessage = "Action is required")]
        [StringLength(100, ErrorMessage = "Action cannot exceed 100 characters")]
        public string Action { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Actor cannot exceed 100 characters")]
        public string Actor { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters")]
        public string Notes { get; set; } = string.Empty;
    }
}
