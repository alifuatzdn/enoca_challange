using EnocaChallenge.Application.DTOs;
using EnocaChallenge.Application.Interfaces;
using EnocaChallenge.BLL.Entities;
using EnocaChallenge.BLL.Interfaces;

namespace EnocaChallenge.Application.Services;

public class CarrierService : ICarrierService
{
  private readonly IGenericRepository<Carrier> _carrierRepository;

  public CarrierService(IGenericRepository<Carrier> carrierRepository)
  {
    _carrierRepository = carrierRepository;
  }

  public async Task<IEnumerable<CarrierDto>> GetAllAsync()
  {
    var carriers = await _carrierRepository.GetAllAsync();
    return carriers.Select(c => new CarrierDto
    {
      CarrierId = c.CarrierId,
      CarrierName = c.CarrierName,
      CarrierIsActive = c.CarrierIsActive,
      CarrierPlusDesiCost = c.CarrierPlusDesiCost
    }).ToList();
  }

  public async Task<string> AddAsync(CarrierCreateDto dto)
  {
    var carrier = new Carrier
    {
      CarrierName = dto.CarrierName,
      CarrierIsActive = dto.CarrierIsActive,
      CarrierPlusDesiCost = dto.CarrierPlusDesiCost
    };
    await _carrierRepository.AddAsync(carrier);
    await _carrierRepository.SaveChangesAsync();
    return "Kargo firması eklendi.";
  }

  public async Task<string> UpdateAsync(CarrierUpdateDto dto)
  {
    var existing = await _carrierRepository.GetByIdAsync(dto.CarrierId);
    if (existing == null) return "Kargo firması bulunamadı!";

    existing.CarrierName = dto.CarrierName;
    existing.CarrierIsActive = dto.CarrierIsActive;
    existing.CarrierPlusDesiCost = dto.CarrierPlusDesiCost;

    _carrierRepository.Update(existing);
    await _carrierRepository.SaveChangesAsync();
    return "Kargo firması güncellendi.";
  }

  public async Task<string> DeleteAsync(int id)
  {
    var existing = await _carrierRepository.GetByIdAsync(id);
    if (existing == null) return "Kargo firması bulunamadı!";

    _carrierRepository.Remove(existing);
    await _carrierRepository.SaveChangesAsync();
    return $"{id} ID'li kayıt silindi.";
  }
}