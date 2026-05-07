namespace EnocaChallenge.BLL.Entities;

public class CarrierConfiguration
{
  public int CarrierConfigurationId { get; set; }
  public int CarrierId { get; set; }
  public int CarrierMaxDesi { get; set; }
  public int CarrierMinDesi { get; set; }
  public decimal CarrierCost { get; set; }

  // Navigation Property
  public Carrier Carrier { get; set; } = null!;
}