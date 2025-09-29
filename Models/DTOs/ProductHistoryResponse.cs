namespace ProductTrackingAPI.Models.DTOs
{
    public class ProductHistoryResponse
    {
        public string ProductId { get; set; } = string.Empty;
        public List<TrackingStep> History { get; set; } = new List<TrackingStep>();
        public int TotalSteps { get; set; }
        public bool ProductExists { get; set; }
    }

    public class TrackingStep
    {
        public string Location { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public long Timestamp { get; set; }
        public string Actor { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public DateTime DateTime => DateTimeOffset.FromUnixTimeSeconds(Timestamp).DateTime;
    }
}
