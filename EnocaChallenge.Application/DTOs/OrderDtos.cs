namespace EnocaChallenge.Application.DTOs;

public class OrderDto
{
  public int OrderId { get; set; }
  public int CarrierId { get; set; }
  public int OrderDesi { get; set; }
  public DateTime OrderDate { get; set; }
  public decimal OrderCarrierCost { get; set; }
}

public class OrderCreateDto
{
  public int OrderDesi { get; set; }
}