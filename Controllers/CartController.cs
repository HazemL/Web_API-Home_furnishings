using AutoMapper;
using Home_furnishings.DTOs.Cart;
using Home_furnishings.DTOs.Common;
using Home_furnishings.Models;
using Home_furnishings.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Home_furnishings.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly ICartRepository _cartRepository;
        private readonly IProductRepository _productRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;

        public CartController(
            ICartRepository cartRepository,
            IProductRepository productRepository,
            UserManager<ApplicationUser> userManager,
            IMapper mapper)
        {
            _cartRepository = cartRepository;
            _productRepository = productRepository;
            _userManager = userManager;
            _mapper = mapper;
        }

        private async Task<int> GetCurrentUserIdAsync()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdClaim, out int userId))
            {
                return userId;
            }
            return 0;
        }

        // GET: api/Cart
        [HttpGet]
        public async Task<ActionResult<ApiResponse<CartDto>>> GetCart()
        {
            var userId = await GetCurrentUserIdAsync();
            if (userId == 0)
            {
                return Unauthorized(ApiResponse<CartDto>.ErrorResponse("User not found"));
            }

            var cart = _cartRepository.GetCartWithProducts(userId);

            if (cart == null || cart.CartProducts == null || !cart.CartProducts.Any())
            {
                return Ok(ApiResponse<CartDto>.SuccessResponse(new CartDto
                {
                    Items = new List<CartItemDto>(),
                    TotalPrice = 0,
                    TotalItems = 0
                }));
            }

            var cartDto = new CartDto
            {
                CartId = cart.CartId,
                Items = _mapper.Map<List<CartItemDto>>(cart.CartProducts),
                TotalItems = cart.CartProducts.Sum(cp => cp.Quantity),
                TotalPrice = cart.CartProducts.Sum(cp => cp.Product.Price * cp.Quantity)
            };

            return Ok(ApiResponse<CartDto>.SuccessResponse(cartDto));
        }

        // POST: api/Cart/Add
        [HttpPost("add")]
        public async Task<ActionResult<ApiResponse<object>>> AddToCart(AddToCartDto addToCartDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList();
                return BadRequest(ApiResponse<object>.ErrorResponse("Validation failed", errors));
            }

            var userId = await GetCurrentUserIdAsync();
            if (userId == 0)
            {
                return Unauthorized(ApiResponse<object>.ErrorResponse("User not found"));
            }

            var product = _productRepository.GetById(addToCartDto.ProductId);
            if (product == null || !product.IsActive)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Product not available"));
            }

            if (product.Quantity < addToCartDto.Quantity)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse($"Only {product.Quantity} items available in stock"));
            }

            var cart = _cartRepository.GetCartByUserId(userId);

            if (cart.CartProducts.Any(cp => cp.ProductId == addToCartDto.ProductId))
            {
                _cartRepository.UpdateProductQuantityInCart(cart.CartId, addToCartDto.ProductId, addToCartDto.Quantity);
            }
            else
            {
                _cartRepository.AddProductToCartWithQuantity(cart.CartId, addToCartDto.ProductId, addToCartDto.Quantity);
            }

            int cartCount = _cartRepository.GetCartItemCount(userId.ToString());
            return Ok(ApiResponse<object>.SuccessResponse(new { cartCount }, "Product added to cart"));
        }

        // PUT: api/Cart/UpdateQuantity
        [HttpPut("update-quantity")]
        public async Task<ActionResult<ApiResponse<object>>> UpdateQuantity([FromBody] AddToCartDto updateDto)
        {
            var userId = await GetCurrentUserIdAsync();
            if (userId == 0)
            {
                return Unauthorized(ApiResponse<object>.ErrorResponse("User not found"));
            }

            if (updateDto.Quantity < 1)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse("Quantity must be at least 1"));
            }

            var product = _productRepository.GetById(updateDto.ProductId);
            if (product == null)
            {
                return NotFound(ApiResponse<object>.ErrorResponse("Product not found"));
            }

            if (updateDto.Quantity > product.Quantity)
            {
                return BadRequest(ApiResponse<object>.ErrorResponse($"Only {product.Quantity} items available"));
            }

            var cart = _cartRepository.GetCartByUserId(userId);
            _cartRepository.UpdateProductQuantityInCart(cart.CartId, updateDto.ProductId, updateDto.Quantity);

            var updatedCart = _cartRepository.GetCartWithProducts(userId);
            float totalPrice = updatedCart.CartProducts.Sum(cp => cp.Product.Price * cp.Quantity);
            float itemSubTotal = product.Price * updateDto.Quantity;

            return Ok(ApiResponse<object>.SuccessResponse(new
            {
                totalPrice,
                itemSubTotal,
                quantity = updateDto.Quantity
            }, "Quantity updated"));
        }

        // DELETE: api/Cart/Remove/5
        [HttpDelete("remove/{productId}")]
        public async Task<ActionResult<ApiResponse<object>>> RemoveFromCart(int productId)
        {
            var userId = await GetCurrentUserIdAsync();
            if (userId == 0)
            {
                return Unauthorized(ApiResponse<object>.ErrorResponse("User not found"));
            }

            var cart = _cartRepository.GetCartByUserId(userId);
            _cartRepository.RemoveProductFromCart(cart.CartId, productId);
            int cartCount = _cartRepository.GetCartItemCount(userId.ToString());
            var updatedCart = _cartRepository.GetCartWithProducts(userId);

            float totalPrice = updatedCart?.CartProducts.Sum(cp => cp.Product.Price * cp.Quantity) ?? 0;

            return Ok(ApiResponse<object>.SuccessResponse(new { cartCount, totalPrice }, "Item removed from cart"));
        }

        // DELETE: api/Cart/Clear
        [HttpDelete("clear")]
        public async Task<ActionResult<ApiResponse<object>>> ClearCart()
        {
            var userId = await GetCurrentUserIdAsync();
            if (userId == 0)
            {
                return Unauthorized(ApiResponse<object>.ErrorResponse("User not found"));
            }

            _cartRepository.ClearCart(userId.ToString());

            return Ok(ApiResponse<object>.SuccessResponse(null, "Cart cleared successfully"));
        }

        // GET: api/Cart/Count
        [HttpGet("count")]
        public async Task<ActionResult<ApiResponse<object>>> GetCartCount()
        {
            var userId = await GetCurrentUserIdAsync();
            if (userId == 0)
            {
                return Ok(ApiResponse<object>.SuccessResponse(new { count = 0 }));
            }

            int count = _cartRepository.GetCartItemCount(userId.ToString());
            return Ok(ApiResponse<object>.SuccessResponse(new { count }));
        }
    }
}