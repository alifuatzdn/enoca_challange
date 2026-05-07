using EnocaChallenge.Application.DTOs;
using EnocaChallenge.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EnocaChallenge.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CarriersController : ControllerBase
{
  private readonly ICarrierService _carrierService;

  public CarriersController(ICarrierService carrierService)
  {
    _carrierService = carrierService;
  }

  [HttpGet]
  public async Task<IActionResult> GetAll()
  {
    var carriers = await _carrierService.GetAllAsync();
    return Ok(carriers);
  }

  [HttpPost]
  public async Task<IActionResult> Add(CarrierCreateDto carrier)
  {
    var result = await _carrierService.AddAsync(carrier);
    return Ok(result);
  }

  [HttpPut]
  public async Task<IActionResult> Update(CarrierUpdateDto carrier)
  {
    var result = await _carrierService.UpdateAsync(carrier);
    return Ok(result);
  }

  [HttpDelete("{id}")]
  public async Task<IActionResult> Delete(int id)
  {
    var result = await _carrierService.DeleteAsync(id);
    return Ok(result);
  }
}