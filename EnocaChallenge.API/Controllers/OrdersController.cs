using EnocaChallenge.Application.DTOs;
using EnocaChallenge.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EnocaChallenge.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrdersController : ControllerBase
{
  private readonly IOrderService _orderService;

  public OrdersController(IOrderService orderService)
  {
    _orderService = orderService;
  }

  [HttpGet]
  public async Task<IActionResult> GetAll()
  {
    var orders = await _orderService.GetAllAsync();
    return Ok(orders);
  }

  [HttpPost]
  public async Task<IActionResult> Add([FromBody] OrderCreateDto dto)
  {
    var result = await _orderService.AddAsync(dto);
    return Ok(result);
  }

  [HttpDelete("{id}")]
  public async Task<IActionResult> Delete(int id)
  {
    var result = await _orderService.DeleteAsync(id);
    return Ok(result);
  }
}