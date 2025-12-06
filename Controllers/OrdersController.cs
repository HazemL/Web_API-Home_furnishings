using AutoMapper;
using Home_furnishings.DTOs.Common;
using Home_furnishings.DTOs.Order;
using Home_furnishings.Models;
using Home_furnishings.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Security.Claims;

namespace Home_furnishings.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly Context _context;
        private readonly ICartRepository _cartRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;

        public OrdersController(
            Context context,
            ICartRepository cartRepository,
            UserManager<ApplicationUser> userManager,
            IMapper mapper)
        {
            _context = context;
            _cartRepository = cartRepository;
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

        // GET: api/Orders
        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<OrderDto>>>> GetOrders()
        {
            var userId = await GetCurrentUserIdAsync();
            if (userId == 0)
            {
                return Unauthorized(ApiResponse<List<OrderDto>>.ErrorResponse("User not found"));
            }

            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Where(o => o.UserId == userId.ToString())
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            var orderDtos = _mapper.Map<List<OrderDto>>(orders);
            return Ok(ApiResponse<List<OrderDto>>.SuccessResponse(orderDtos));
        }

        // GET: api/Orders/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<OrderDto>>> GetOrder(int id)
        {
            var userId = await GetCurrentUserIdAsync();
            if (userId == 0)
            {
                return Unauthorized(ApiResponse<OrderDto>.ErrorResponse("User not found"));
            }

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.OrderId == id && o.UserId == userId.ToString());

            if (order == null)
            {
                return NotFound(ApiResponse<OrderDto>.ErrorResponse("Order not found"));
            }

            var orderDto = _mapper.Map<OrderDto>(order);
            return Ok(ApiResponse<OrderDto>.SuccessResponse(orderDto));
        }

        // POST: api/Orders/Checkout
        [HttpPost("checkout")]
        public async Task<ActionResult<ApiResponse<OrderDto>>> Checkout(CreateOrderDto createOrderDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList();
                return BadRequest(ApiResponse<OrderDto>.ErrorResponse("Validation failed", errors));
            }

            var userId = await GetCurrentUserIdAsync();
            if (userId == 0)
            {
                return Unauthorized(ApiResponse<OrderDto>.ErrorResponse("User not found"));
            }

            var cart = _cartRepository.GetCartWithProducts(userId);

            if (cart == null || !cart.CartProducts.Any())
            {
                return BadRequest(ApiResponse<OrderDto>.ErrorResponse("Your cart is empty"));
            }

            try
            {
                float subtotal = cart.CartProducts.Sum(cp => cp.Product.Price * cp.Quantity);
                float shippingCost = 10.00f;
                float tax = subtotal * 0.1f;
                float grandTotal = subtotal + shippingCost + tax;

                var order = new Order
                {
                    UserId = userId.ToString(),
                    OrderDate = DateTime.Now,
                    TotalAmount = (decimal)grandTotal,
                    OrderStatus = "Pending",
                    ShippingAddress = createOrderDto.ShippingAddress,
                    ShippingCity = createOrderDto.ShippingCity,
                    ShippingPostalCode = createOrderDto.PostalCode ?? "",
                    ShippingCountry = "USA",
                    PhoneNumber = createOrderDto.PhoneNumber,
                    Notes = createOrderDto.Notes ?? "",
                    ShippingCost = (decimal)shippingCost,
                    Tax = (decimal)tax,
                    OrderItems = new List<OrderItem>()
                };

                foreach (var cartProduct in cart.CartProducts)
                {
                    order.OrderItems.Add(new OrderItem
                    {
                        ProductId = cartProduct.ProductId,
                        Quantity = cartProduct.Quantity,
                        UnitPrice = (decimal)cartProduct.Product.Price,
                        Discount = 0
                    });
                }

                _context.Orders.Add(order);
              //  await _context.SaveChangesAsync();

                var payment = new Payment
                {
                    OrderId = order.OrderId,
                    Amount = (float)order.TotalAmount,
                    PaymentDate = DateTime.Now,
                    PaymentMethod = createOrderDto.PaymentMethod
                };

                _context.Payments.Add(payment);
             //   await _context.SaveChangesAsync();

                _cartRepository.ClearCart(userId.ToString());

                var orderDto = _mapper.Map<OrderDto>(order);
                return Ok(ApiResponse<OrderDto>.SuccessResponse(orderDto, "Order placed successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<OrderDto>.ErrorResponse("Error processing your order", new List<string> { ex.Message }));
            }
        }
    }
}
