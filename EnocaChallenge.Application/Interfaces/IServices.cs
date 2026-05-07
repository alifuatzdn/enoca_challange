using EnocaChallenge.Application.DTOs;

namespace EnocaChallenge.Application.Interfaces;

public interface ICarrierService
{
  Task<IEnumerable<CarrierDto>> GetAllAsync();
  Task<string> AddAsync(CarrierCreateDto dto);
  Task<string> UpdateAsync(CarrierUpdateDto dto);
  Task<string> DeleteAsync(int id);
}

public interface ICarrierConfigurationService
{
  Task<IEnumerable<CarrierConfigurationDto>> GetAllAsync();
  Task<string> AddAsync(CarrierConfigurationCreateDto dto);
  Task<string> UpdateAsync(CarrierConfigurationUpdateDto dto);
  Task<string> DeleteAsync(int id);
}

public interface IOrderService
{
  Task<IEnumerable<OrderDto>> GetAllAsync();
  Task<string> AddAsync(OrderCreateDto dto);
  Task<string> DeleteAsync(int id);
}