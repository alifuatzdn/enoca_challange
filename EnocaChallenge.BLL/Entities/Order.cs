namespace EnocaChallenge.BLL.Entities;

public class Order
{
  public int OrderId { get; set; }
  public int CarrierId { get; set; }
  public int OrderDesi { get; set; }
  public DateTime OrderDate { get; set; }
  public decimal OrderCarrierCost { get; set; }

  // Navigation Property
  public Carrier Carrier { get; set; } = null!;
}