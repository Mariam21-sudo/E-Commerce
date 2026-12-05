
using Application.Dtos;
using Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace E_Commerce.API.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly CartService _service;

        public CartController(CartService service)
        {
            _service = service;
        }

        private int? GetCurrentUserId()
        {
            var userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            return int.TryParse(userIdValue, out var userId)
                ? userId
                : null;
        }

        
        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized();

            var cart = await _service.GetCartAsync(userId.Value);

            if (cart == null)
                return NotFound();

            return Ok(cart);
        }

        
        [HttpPost("items")]
        public async Task<IActionResult> AddToCart(
            AddToCartDto dto)
        {
            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized();

            var result = await _service.AddToCartAsync(
                userId.Value, dto);

            if (!result)
                return BadRequest("Unable to add product to cart");

            return Ok("Product added successfully");
        }

        
        [HttpPut("items/{itemId}")]
        public async Task<IActionResult> UpdateItem(
            int itemId, UpdateCartItemDto dto)
        {
            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized();

            var result = await _service.UpdateCartItemAsync(
                userId.Value, itemId, dto);

            if (!result)
                return BadRequest("Unable to update cart item");

            return Ok("Cart item updated successfully");
        }

        
        [HttpDelete("items/{itemId}")]
        public async Task<IActionResult> RemoveItem(int itemId)
        {
            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized();

            var result = await _service.RemoveItemAsync(
                userId.Value, itemId);

            if (!result)
                return NotFound();

            return Ok("Item removed successfully");
        }

    
        [HttpDelete("clear")]
        public async Task<IActionResult> ClearCart()
        {
            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized();

            var result = await _service.ClearCartAsync(
                userId.Value);

            if (!result)
                return NotFound();

            return Ok("Cart cleared successfully");
        }
    }
}
