using Nethereum.Web3;
using Nethereum.Web3.Accounts;
using Nethereum.Contracts;
using Nethereum.ABI.FunctionEncoding.Attributes;
using Nethereum.Hex.HexTypes;
using ProductTrackingAPI.Configuration;
using ProductTrackingAPI.Models;
using Microsoft.Extensions.Options;

namespace ProductTrackingAPI.Services
{
    public class BlockchainService : IBlockchainService
    {
        private readonly Web3 _web3;
        private readonly Contract _contract;
        private readonly Account _account;

        public BlockchainService(IOptions<BlockchainSettings> blockchainSettings)
        {
            var settings = blockchainSettings.Value;
            
            // Tạo account từ private key
            _account = new Account(settings.PrivateKey);
            
            // Tạo Web3 instance
            _web3 = new Web3(_account, settings.RpcUrl);
            
            // Contract ABI (Application Binary Interface)
            var contractAbi = GetContractAbi();
            
            // Tạo contract instance
            _contract = _web3.Eth.GetContract(contractAbi, settings.ContractAddress);
        }

        public async Task<string> AddTrackingStepAsync(string productId, string location, string action, string actor, string notes)
        {
            try
            {
                var addTrackingStepFunction = _contract.GetFunction("addTrackingStep");
                
                var gasEstimate = await addTrackingStepFunction.EstimateGasAsync(productId, location, action, actor, notes);
                var gasPrice = await _web3.Eth.GasPrice.SendRequestAsync();
                
                var transactionReceipt = await addTrackingStepFunction.SendTransactionAndWaitForReceiptAsync(
                    _account.Address,
                    new HexBigInteger(gasEstimate.Value * 2), // Tăng gas limit để đảm bảo
                    new HexBigInteger(gasPrice.Value),
                    new HexBigInteger(0),
                    CancellationToken.None,
                    productId, location, action, actor, notes);

                return transactionReceipt.TransactionHash;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to add tracking step: {ex.Message}", ex);
            }
        }

        public async Task<List<TrackingStep>> GetProductHistoryAsync(string productId)
        {
            try
            {
                var getProductHistoryFunction = _contract.GetFunction("getProductHistory");
                var history = await getProductHistoryFunction.CallDeserializingToObjectAsync<ProductHistoryResult>(productId);
                
                return history.Steps.Select(step => new TrackingStep
                {
                    ProductId = step.ProductId,
                    Location = step.Location,
                    Action = step.Action,
                    Timestamp = (long)step.Timestamp.Value,
                    Actor = step.Actor,
                    Notes = step.Notes
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to get product history: {ex.Message}", ex);
            }
        }

        public async Task<bool> ProductExistsAsync(string productId)
        {
            try
            {
                var productExistsFunction = _contract.GetFunction("productExists");
                return await productExistsFunction.CallAsync<bool>(productId);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to check if product exists: {ex.Message}", ex);
            }
        }

        public async Task<TrackingStep?> GetLastStepAsync(string productId)
        {
            try
            {
                var getLastStepFunction = _contract.GetFunction("getLastStep");
                var lastStep = await getLastStepFunction.CallDeserializingToObjectAsync<ContractTrackingStep>(productId);
                
                return new TrackingStep
                {
                    ProductId = lastStep.ProductId,
                    Location = lastStep.Location,
                    Action = lastStep.Action,
                    Timestamp = (long)lastStep.Timestamp.Value,
                    Actor = lastStep.Actor,
                    Notes = lastStep.Notes
                };
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("No tracking history found"))
                    return null;
                    
                throw new Exception($"Failed to get last step: {ex.Message}", ex);
            }
        }

        public async Task<int> GetHistoryLengthAsync(string productId)
        {
            try
            {
                var getHistoryLengthFunction = _contract.GetFunction("getHistoryLength");
                var length = await getHistoryLengthFunction.CallAsync<Nethereum.Hex.HexTypes.HexBigInteger>(productId);
                return (int)length.Value;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to get history length: {ex.Message}", ex);
            }
        }

        private string GetContractAbi()
        {
            // Contract ABI được tạo từ smart contract
            return @"[
                {
                    ""inputs"": [
                        {""internalType"": ""string"", ""name"": ""_productId"", ""type"": ""string""},
                        {""internalType"": ""string"", ""name"": ""_location"", ""type"": ""string""},
                        {""internalType"": ""string"", ""name"": ""_action"", ""type"": ""string""},
                        {""internalType"": ""string"", ""name"": ""_actor"", ""type"": ""string""},
                        {""internalType"": ""string"", ""name"": ""_notes"", ""type"": ""string""}
                    ],
                    ""name"": ""addTrackingStep"",
                    ""outputs"": [],
                    ""stateMutability"": ""nonpayable"",
                    ""type"": ""function""
                },
                {
                    ""inputs"": [
                        {""internalType"": ""string"", ""name"": ""_productId"", ""type"": ""string""}
                    ],
                    ""name"": ""getProductHistory"",
                    ""outputs"": [
                        {
                            ""components"": [
                                {""internalType"": ""string"", ""name"": ""productId"", ""type"": ""string""},
                                {""internalType"": ""string"", ""name"": ""location"", ""type"": ""string""},
                                {""internalType"": ""string"", ""name"": ""action"", ""type"": ""string""},
                                {""internalType"": ""uint256"", ""name"": ""timestamp"", ""type"": ""uint256""},
                                {""internalType"": ""string"", ""name"": ""actor"", ""type"": ""string""},
                                {""internalType"": ""string"", ""name"": ""notes"", ""type"": ""string""}
                            ],
                            ""internalType"": ""struct ProductTracking.TrackingStep[]"",
                            ""name"": """",
                            ""type"": ""tuple[]""
                        }
                    ],
                    ""stateMutability"": ""view"",
                    ""type"": ""function""
                },
                {
                    ""inputs"": [
                        {""internalType"": ""string"", ""name"": ""_productId"", ""type"": ""string""}
                    ],
                    ""name"": ""productExists"",
                    ""outputs"": [
                        {""internalType"": ""bool"", ""name"": """", ""type"": ""bool""}
                    ],
                    ""stateMutability"": ""view"",
                    ""type"": ""function""
                },
                {
                    ""inputs"": [
                        {""internalType"": ""string"", ""name"": ""_productId"", ""type"": ""string""}
                    ],
                    ""name"": ""getLastStep"",
                    ""outputs"": [
                        {
                            ""components"": [
                                {""internalType"": ""string"", ""name"": ""productId"", ""type"": ""string""},
                                {""internalType"": ""string"", ""name"": ""location"", ""type"": ""string""},
                                {""internalType"": ""string"", ""name"": ""action"", ""type"": ""string""},
                                {""internalType"": ""uint256"", ""name"": ""timestamp"", ""type"": ""uint256""},
                                {""internalType"": ""string"", ""name"": ""actor"", ""type"": ""string""},
                                {""internalType"": ""string"", ""name"": ""notes"", ""type"": ""string""}
                            ],
                            ""internalType"": ""struct ProductTracking.TrackingStep"",
                            ""name"": """",
                            ""type"": ""tuple""
                        }
                    ],
                    ""stateMutability"": ""view"",
                    ""type"": ""function""
                },
                {
                    ""inputs"": [
                        {""internalType"": ""string"", ""name"": ""_productId"", ""type"": ""string""}
                    ],
                    ""name"": ""getHistoryLength"",
                    ""outputs"": [
                        {""internalType"": ""uint256"", ""name"": """", ""type"": ""uint256""}
                    ],
                    ""stateMutability"": ""view"",
                    ""type"": ""function""
                }
            ]";
        }
    }

    // Classes để deserialize response từ smart contract
    [FunctionOutput]
    public class ProductHistoryResult
    {
        [Parameter("tuple[]", "steps", 1)]
        public ContractTrackingStep[] Steps { get; set; } = Array.Empty<ContractTrackingStep>();
    }

    [FunctionOutput]
    public class ContractTrackingStep
    {
        [Parameter("string", "productId", 1)]
        public string ProductId { get; set; } = string.Empty;

        [Parameter("string", "location", 2)]
        public string Location { get; set; } = string.Empty;

        [Parameter("string", "action", 3)]
        public string Action { get; set; } = string.Empty;

        [Parameter("uint256", "timestamp", 4)]
        public HexBigInteger Timestamp { get; set; } = new HexBigInteger(0);

        [Parameter("string", "actor", 5)]
        public string Actor { get; set; } = string.Empty;

        [Parameter("string", "notes", 6)]
        public string Notes { get; set; } = string.Empty;
    }
}
