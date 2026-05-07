using EnocaChallenge.Application.DTOs;
using EnocaChallenge.Application.Interfaces;
using EnocaChallenge.BLL.Entities;
using EnocaChallenge.BLL.Interfaces;

namespace EnocaChallenge.Application.Services;

public class OrderService : IOrderService
{
  private readonly IGenericRepository<Order> _orderRepository;
  private readonly IGenericRepository<CarrierConfiguration> _carrierConfigRepository;
  private readonly IGenericRepository<Carrier> _carrierRepository;

  public OrderService(
      IGenericRepository<Order> orderRepository,
      IGenericRepository<CarrierConfiguration> carrierConfigRepository,
      IGenericRepository<Carrier> carrierRepository)
  {
    _orderRepository = orderRepository;
    _carrierConfigRepository = carrierConfigRepository;
    _carrierRepository = carrierRepository;
  }

  public async Task<IEnumerable<OrderDto>> GetAllAsync()
  {
    var orders = await _orderRepository.GetAllAsync();
    return orders.Select(o => new OrderDto
    {
      OrderId = o.OrderId,
      CarrierId = o.CarrierId,
      OrderDesi = o.OrderDesi,
      OrderDate = o.OrderDate,
      OrderCarrierCost = o.OrderCarrierCost
    }).ToList();
  }

  public async Task<string> AddAsync(OrderCreateDto dto)
  {
    int orderDesi = dto.OrderDesi;
    var allConfigs = await _carrierConfigRepository.GetAllAsync();
    if (!allConfigs.Any())
      return "Sistemde kayıtlı kargo konfigürasyonu bulunmamaktadır!";

    // 1. Find the configurations that match the desi (volumetric weight) range
    var suitableConfigs = allConfigs.Where(c => orderDesi >= c.CarrierMinDesi && orderDesi <= c.CarrierMaxDesi).ToList();

    CarrierConfiguration? selectedConfig = null;
    decimal calculatedCost = 0;

    if (suitableConfigs.Any())
    {
      /*
      a. The price values of that shipping company should be retrieved 
         and recorded as the shipping cost of the order.
         Among the available shipping companies, the one with the lowest price will be selected.
      */
      selectedConfig = suitableConfigs.OrderBy(c => c.CarrierCost).First();
      calculatedCost = selectedConfig.CarrierCost;
    }
    else
    {
      /*
      2. If the order's desi does not fall into any range
         Find the closest desi (the configuration with the smallest difference)
      */
      selectedConfig = allConfigs.OrderBy(c =>
          Math.Min(Math.Abs(c.CarrierMinDesi - orderDesi), Math.Abs(c.CarrierMaxDesi - orderDesi))
      ).First();

      var carrier = await _carrierRepository.GetByIdAsync(selectedConfig.CarrierId);
      if (carrier == null) return "Kargo firması bulunamadı!";

      /*
      c. Calculate the desi difference
         Since it exceeds the limits, we take the distance to the nearest boundary.
      */
      int diff = 0;
      if (orderDesi > selectedConfig.CarrierMaxDesi)
        diff = orderDesi - selectedConfig.CarrierMaxDesi;
      else if (orderDesi < selectedConfig.CarrierMinDesi)
        diff = selectedConfig.CarrierMinDesi - orderDesi;

      // d. Multiply the difference by the +1 desi price and add it to the shipping cost.
      calculatedCost = selectedConfig.CarrierCost + (diff * carrier.CarrierPlusDesiCost);
    }

    var newOrder = new Order
    {
      CarrierId = selectedConfig.CarrierId,
      OrderDesi = orderDesi,
      OrderDate = DateTime.Now,
      OrderCarrierCost = calculatedCost
    };

    await _orderRepository.AddAsync(newOrder);
    await _orderRepository.SaveChangesAsync();

    return $"Sipariş eklendi. Seçilen Kargo ID: {newOrder.CarrierId}, Kargo Ücreti: {calculatedCost}₺";
  }

  public async Task<string> DeleteAsync(int id)
  {
    var order = await _orderRepository.GetByIdAsync(id);
    if (order == null) return "Sipariş bulunamadı.";

    _orderRepository.Remove(order);
    await _orderRepository.SaveChangesAsync();
    return $"{id} ID'li kayıt silindi.";
  }
}