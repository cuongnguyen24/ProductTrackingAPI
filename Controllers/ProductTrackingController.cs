using Microsoft.AspNetCore.Mvc;
using ProductTrackingAPI.Models.DTOs;
using ProductTrackingAPI.Services;
using System.ComponentModel.DataAnnotations;

namespace ProductTrackingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductTrackingController : ControllerBase
    {
        private readonly IBlockchainService _blockchainService;
        private readonly ILogger<ProductTrackingController> _logger;

        public ProductTrackingController(
            IBlockchainService blockchainService, 
            ILogger<ProductTrackingController> logger)
        {
            _blockchainService = blockchainService;
            _logger = logger;
        }

        /// <summary>
        /// Thêm bước di chuyển mới cho sản phẩm
        /// </summary>
        /// <param name="request">Thông tin bước di chuyển</param>
        /// <returns>Hash của transaction</returns>
        [HttpPost("add-step")]
        public async Task<ActionResult<ApiResponse<string>>> AddTrackingStep([FromBody] AddTrackingStepRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ApiResponse<string>.ErrorResponse(
                        "Invalid input data", 
                        string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage))
                    ));
                }

                _logger.LogInformation($"Adding tracking step for product {request.ProductId}");

                var transactionHash = await _blockchainService.AddTrackingStepAsync(
                    request.ProductId,
                    request.Location,
                    request.Action,
                    request.Actor,
                    request.Notes
                );

                _logger.LogInformation($"Transaction successful: {transactionHash}");

                return Ok(ApiResponse<string>.SuccessResponse(
                    transactionHash,
                    "Tracking step added successfully"
                ));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error adding tracking step for product {request.ProductId}");
                return StatusCode(500, ApiResponse<string>.ErrorResponse(
                    ex.Message,
                    "Failed to add tracking step"
                ));
            }
        }

        /// <summary>
        /// Lấy lịch sử đầy đủ của một sản phẩm
        /// </summary>
        /// <param name="productId">Mã sản phẩm</param>
        /// <returns>Lịch sử di chuyển của sản phẩm</returns>
        [HttpGet("history/{productId}")]
        public async Task<ActionResult<ApiResponse<ProductHistoryResponse>>> GetProductHistory([Required] string productId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(productId))
                {
                    return BadRequest(ApiResponse<ProductHistoryResponse>.ErrorResponse(
                        "Product ID is required",
                        "Invalid product ID"
                    ));
                }

                _logger.LogInformation($"Getting history for product {productId}");

                var exists = await _blockchainService.ProductExistsAsync(productId);
                if (!exists)
                {
                    return NotFound(ApiResponse<ProductHistoryResponse>.ErrorResponse(
                        "Product not found",
                        "No tracking history found for this product"
                    ));
                }

                var history = await _blockchainService.GetProductHistoryAsync(productId);
                var totalSteps = await _blockchainService.GetHistoryLengthAsync(productId);

                var response = new ProductHistoryResponse
                {
                    ProductId = productId,
                    History = history.Select(step => new TrackingStep
                    {
                        Location = step.Location,
                        Action = step.Action,
                        Timestamp = step.Timestamp,
                        Actor = step.Actor,
                        Notes = step.Notes
                    }).ToList(),
                    TotalSteps = totalSteps,
                    ProductExists = true
                };

                return Ok(ApiResponse<ProductHistoryResponse>.SuccessResponse(
                    response,
                    "Product history retrieved successfully"
                ));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting history for product {productId}");
                return StatusCode(500, ApiResponse<ProductHistoryResponse>.ErrorResponse(
                    ex.Message,
                    "Failed to get product history"
                ));
            }
        }

        /// <summary>
        /// Lấy bước cuối cùng của một sản phẩm
        /// </summary>
        /// <param name="productId">Mã sản phẩm</param>
        /// <returns>Bước di chuyển cuối cùng</returns>
        [HttpGet("last-step/{productId}")]
        public async Task<ActionResult<ApiResponse<TrackingStep>>> GetLastStep([Required] string productId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(productId))
                {
                    return BadRequest(ApiResponse<TrackingStep>.ErrorResponse(
                        "Product ID is required",
                        "Invalid product ID"
                    ));
                }

                _logger.LogInformation($"Getting last step for product {productId}");

                var lastStep = await _blockchainService.GetLastStepAsync(productId);
                if (lastStep == null)
                {
                    return NotFound(ApiResponse<TrackingStep>.ErrorResponse(
                        "No tracking history found",
                        "Product has no tracking history"
                    ));
                }

                var response = new TrackingStep
                {
                    Location = lastStep.Location,
                    Action = lastStep.Action,
                    Timestamp = lastStep.Timestamp,
                    Actor = lastStep.Actor,
                    Notes = lastStep.Notes
                };

                return Ok(ApiResponse<TrackingStep>.SuccessResponse(
                    response,
                    "Last step retrieved successfully"
                ));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting last step for product {productId}");
                return StatusCode(500, ApiResponse<TrackingStep>.ErrorResponse(
                    ex.Message,
                    "Failed to get last step"
                ));
            }
        }

        /// <summary>
        /// Kiểm tra xem sản phẩm có tồn tại trong hệ thống không
        /// </summary>
        /// <param name="productId">Mã sản phẩm</param>
        /// <returns>Trạng thái tồn tại của sản phẩm</returns>
        [HttpGet("exists/{productId}")]
        public async Task<ActionResult<ApiResponse<bool>>> ProductExists([Required] string productId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(productId))
                {
                    return BadRequest(ApiResponse<bool>.ErrorResponse(
                        "Product ID is required",
                        "Invalid product ID"
                    ));
                }

                _logger.LogInformation($"Checking if product {productId} exists");

                var exists = await _blockchainService.ProductExistsAsync(productId);

                return Ok(ApiResponse<bool>.SuccessResponse(
                    exists,
                    exists ? "Product exists" : "Product does not exist"
                ));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error checking if product {productId} exists");
                return StatusCode(500, ApiResponse<bool>.ErrorResponse(
                    ex.Message,
                    "Failed to check product existence"
                ));
            }
        }

        /// <summary>
        /// Lấy số lượng bước trong lịch sử của sản phẩm
        /// </summary>
        /// <param name="productId">Mã sản phẩm</param>
        /// <returns>Số lượng bước trong lịch sử</returns>
        [HttpGet("count/{productId}")]
        public async Task<ActionResult<ApiResponse<int>>> GetHistoryLength([Required] string productId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(productId))
                {
                    return BadRequest(ApiResponse<int>.ErrorResponse(
                        "Product ID is required",
                        "Invalid product ID"
                    ));
                }

                _logger.LogInformation($"Getting history length for product {productId}");

                var length = await _blockchainService.GetHistoryLengthAsync(productId);

                return Ok(ApiResponse<int>.SuccessResponse(
                    length,
                    $"Product has {length} tracking steps"
                ));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting history length for product {productId}");
                return StatusCode(500, ApiResponse<int>.ErrorResponse(
                    ex.Message,
                    "Failed to get history length"
                ));
            }
        }
    }
}
