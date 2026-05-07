using EnocaChallenge.Application.DTOs;
using EnocaChallenge.Application.Interfaces;
using EnocaChallenge.BLL.Entities;
using EnocaChallenge.BLL.Interfaces;

namespace EnocaChallenge.Application.Services;

public class CarrierConfigurationService : ICarrierConfigurationService
{
  private readonly IGenericRepository<CarrierConfiguration> _configRepository;

  public CarrierConfigurationService(IGenericRepository<CarrierConfiguration> configRepository)
  {
    _configRepository = configRepository;
  }

  public async Task<IEnumerable<CarrierConfigurationDto>> GetAllAsync()
  {
    var configs = await _configRepository.GetAllAsync();
    return configs.Select(c => new CarrierConfigurationDto
    {
      CarrierConfigurationId = c.CarrierConfigurationId,
      CarrierId = c.CarrierId,
      CarrierMaxDesi = c.CarrierMaxDesi,
      CarrierMinDesi = c.CarrierMinDesi,
      CarrierCost = c.CarrierCost
    }).ToList();
  }

  public async Task<string> AddAsync(CarrierConfigurationCreateDto dto)
  {
    var config = new CarrierConfiguration
    {
      CarrierId = dto.CarrierId,
      CarrierMaxDesi = dto.CarrierMaxDesi,
      CarrierMinDesi = dto.CarrierMinDesi,
      CarrierCost = dto.CarrierCost
    };
    await _configRepository.AddAsync(config);
    await _configRepository.SaveChangesAsync();
    return "Kargo konfigürasyonu eklendi.";
  }

  public async Task<string> UpdateAsync(CarrierConfigurationUpdateDto dto)
  {
    var existing = await _configRepository.GetByIdAsync(dto.CarrierConfigurationId);
    if (existing == null) return "Kargo konfigürasyonu bulunamadı!";

    existing.CarrierId = dto.CarrierId;
    existing.CarrierCost = dto.CarrierCost;
    existing.CarrierMaxDesi = dto.CarrierMaxDesi;
    existing.CarrierMinDesi = dto.CarrierMinDesi;

    _configRepository.Update(existing);
    await _configRepository.SaveChangesAsync();
    return "Kargo konfigürasyonu güncellendi.";
  }

  public async Task<string> DeleteAsync(int id)
  {
    var existing = await _configRepository.GetByIdAsync(id);
    if (existing == null) return "Kargo konfigürasyonu bulunamadı!";

    _configRepository.Remove(existing);
    await _configRepository.SaveChangesAsync();
    return $"{id} ID'li kayıt silindi.";
  }
}