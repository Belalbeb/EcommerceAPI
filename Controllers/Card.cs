using ecommerce.Dto;
using ecommerce.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace ecommerce.Controllers
{
    [Route("/[controller]")]
    [ApiController]
    public class Card : ControllerBase
    {
        private readonly EcommContext _context;

        public Card(EcommContext context)
        {
            _context = context;
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddToCart(AddToCartDto dto)
        {
            var cart = await _context.Cart
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.UserId == dto.UserId);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = dto.UserId,
                    Products = new List<CartItem>
                {
                    new CartItem { ProductId = dto.ProductId, Quantity = dto.Quantity }
                }
                };

                _context.Cart.Add(cart);
            }
            else
            {
                var existingItem = cart.Products.FirstOrDefault(p => p.ProductId == dto.ProductId);
                if (existingItem != null)
                {
                    existingItem.Quantity += dto.Quantity;
                }
                else
                {
                    cart.Products.Add(new CartItem { ProductId = dto.ProductId, Quantity = dto.Quantity });
                }
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Product added to cart", cart });
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateCartItem(AddToCartDto dto)
        {
            var cart = await _context.Cart
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.UserId == dto.UserId);

            if (cart == null)
                return NotFound("Cart not found");

            var item = cart.Products.FirstOrDefault(p => p.ProductId == dto.ProductId);
            if (item == null)
                return NotFound("Product not in cart");

            item.Quantity = dto.Quantity;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Cart updated", cart });
        }

        [HttpDelete("remove")]
        public async Task<IActionResult> RemoveFromCart(AddToCartDto dto)
        {
            var cart = await _context.Cart
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.UserId == dto.UserId);

            if (cart == null)
                return NotFound("Cart not found");

            cart.Products.RemoveAll(p => p.ProductId == dto.ProductId);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Product removed from cart", cart });
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetCart(string userId)
        {
            var cart = await _context.Cart
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
                return NotFound("Cart not found");

            return Ok(new { message = "Cart fetched", cart });
        }

        [HttpPut("clear")]
        public async Task<IActionResult> ClearCart([FromBody] string userId)
        {
            var cart = await _context.Cart
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
                return NotFound("Cart not found");

            cart.Products.Clear();
            await _context.SaveChangesAsync();

            return Ok(new { message = "Cart cleared", cart });
        }
    }
}
