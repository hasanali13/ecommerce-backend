using System.Security.Claims;
using Ecommerce.Application.DTOs;
using Ecommerce.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.API.Controllers;

[ApiController]
[Route("api/cart")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<CartDto>> GetCart()
    {
        var result = await _cartService.GetCartAsync(UserId);
        return Ok(result);
    }

    [HttpPost("add")]
    public async Task<ActionResult<CartDto>> AddToCart([FromBody] AddToCartDto dto)
    {
        var result = await _cartService.AddToCartAsync(UserId, dto);
        return Ok(result);
    }

    [HttpDelete("remove/{productId}")]
    public async Task<ActionResult<CartDto>> RemoveFromCart(int productId)
    {
        var result = await _cartService.RemoveFromCartAsync(UserId, productId);
        return Ok(result);
    }
}
