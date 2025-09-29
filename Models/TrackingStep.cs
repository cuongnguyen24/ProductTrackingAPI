namespace ProductTrackingAPI.Models
{
    public class TrackingStep
    {
        public string ProductId { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public long Timestamp { get; set; }
        public string Actor { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public DateTime DateTime => DateTimeOffset.FromUnixTimeSeconds(Timestamp).DateTime;
    }
}
