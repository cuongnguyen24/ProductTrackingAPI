namespace ProductTrackingAPI.Configuration
{
    public class BlockchainSettings
    {
        public const string SectionName = "Blockchain";
        
        public string RpcUrl { get; set; } = string.Empty;
        public string ContractAddress { get; set; } = string.Empty;
        public string PrivateKey { get; set; } = string.Empty;
    }
}
