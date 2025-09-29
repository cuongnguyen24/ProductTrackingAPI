using ProductTrackingAPI.Models;

namespace ProductTrackingAPI.Services
{
    public interface IBlockchainService
    {
        Task<string> AddTrackingStepAsync(string productId, string location, string action, string actor, string notes);
        Task<List<TrackingStep>> GetProductHistoryAsync(string productId);
        Task<bool> ProductExistsAsync(string productId);
        Task<TrackingStep?> GetLastStepAsync(string productId);
        Task<int> GetHistoryLengthAsync(string productId);
    }
}
