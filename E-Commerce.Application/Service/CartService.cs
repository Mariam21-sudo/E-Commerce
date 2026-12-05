
using Application.Dtos;
using Domain.Interface;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Interfaces;

namespace Application.Services
{
    public class CartService
    {
        private readonly ICartRpository _cartRepository;
        private readonly IProductRepository _productRepository;

        public CartService(
            ICartRpository cartRepository,
            IProductRepository productRepository)
        {
            _cartRepository = cartRepository;
            _productRepository = productRepository;
        }

        // Get Cart
        public async Task<CartDto?> GetCartAsync(int userId)
        {
            var cart = await _cartRepository.GetByUserIdAsync(userId);

            if (cart == null)
                return null;

            return new CartDto
            {
                Id = cart.Id,
                CreatedAt = cart.CreatedAt,

                Items = cart.Items.Select(i => new CartItemDto
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    Subtotal = i.Quantity * i.UnitPrice
                }).ToList(),

                TotalPrice = cart.Items.Sum(
                    i => i.Quantity * i.UnitPrice)
            };
        }

        // Add Product To Cart
        public async Task<bool> AddToCartAsync(
            int userId, AddToCartDto dto)
        {
            if (dto.Quantity <= 0)
                return false;

            var product = await _productRepository.GetByIdAsync(
                dto.ProductId);

            if (product == null || product.Stock < dto.Quantity)
                return false;

            var cart = await _cartRepository.GetByUserIdAsync(userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId,
                    CreatedAt = DateTime.Now
                };

                await _cartRepository.AddAsync(cart);
            }

            var existingItem = cart.Items
                .FirstOrDefault(i => i.ProductId == dto.ProductId);

            if (existingItem != null)
            {
                if (product.Stock < existingItem.Quantity + dto.Quantity)
                    return false;

                existingItem.Quantity += dto.Quantity;

                await _cartRepository.UpdateItemAsync(existingItem);
            }
            else
            {
                var item = new CartItem
                {
                    CartId = cart.Id,
                    ProductId = product.Id,
                    Quantity = dto.Quantity,
                    UnitPrice = product.Price
                };

                await _cartRepository.AddItemCart(item);
            }

            return true;
        }

        // Update Cart Item
        public async Task<bool> UpdateCartItemAsync(
            int userId, int itemId, UpdateCartItemDto dto)
        {
            if (dto.Quantity <= 0)
                return false;

            var cart = await _cartRepository.GetByUserIdAsync(userId);

            if (cart == null)
                return false;

            var item = cart.Items.FirstOrDefault(
                i => i.Id == itemId);

            if (item == null)
                return false;

            var product = await _productRepository.GetByIdAsync(
                item.ProductId);

            if (product == null || dto.Quantity > product.Stock)
                return false;

            item.Quantity = dto.Quantity;

            await _cartRepository.UpdateItemAsync(item);

            return true;
        }

        // Remove Item
        public async Task<bool> RemoveItemAsync(
            int userId, int itemId)
        {
            var cart = await _cartRepository.GetByUserIdAsync(userId);

            if (cart == null)
                return false;

            var item = cart.Items.FirstOrDefault(
                i => i.Id == itemId);

            if (item == null)
                return false;

            await _cartRepository.RemoveItemAsync(item);

            return true;
        }

        // Clear Cart
        public async Task<bool> ClearCartAsync(int userId)
        {
            var cart = await _cartRepository.GetByUserIdAsync(userId);

            if (cart == null)
                return false;

            foreach (var item in cart.Items.ToList())
            {
                await _cartRepository.RemoveItemAsync(item);
            }

            return true;
        }
    }
}
