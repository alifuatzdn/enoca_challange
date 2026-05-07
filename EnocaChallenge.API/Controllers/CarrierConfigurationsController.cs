using EnocaChallenge.Application.DTOs;
using EnocaChallenge.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EnocaChallenge.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CarrierConfigurationsController : ControllerBase
{
  private readonly ICarrierConfigurationService _configService;

  public CarrierConfigurationsController(ICarrierConfigurationService configService)
  {
    _configService = configService;
  }

  [HttpGet]
  public async Task<IActionResult> GetAll()
  {
    var configs = await _configService.GetAllAsync();
    return Ok(configs);
  }

  [HttpPost]
  public async Task<IActionResult> Add(CarrierConfigurationCreateDto configuration)
  {
    var result = await _configService.AddAsync(configuration);
    return Ok(result);
  }

  [HttpPut]
  public async Task<IActionResult> Update(CarrierConfigurationUpdateDto configuration)
  {
    var result = await _configService.UpdateAsync(configuration);
    return Ok(result);
  }

  [HttpDelete("{id}")]
  public async Task<IActionResult> Delete(int id)
  {
    var result = await _configService.DeleteAsync(id);
    return Ok(result);
  }
}