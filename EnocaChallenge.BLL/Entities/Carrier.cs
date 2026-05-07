namespace EnocaChallenge.BLL.Entities;

public class Carrier
{
  public int CarrierId { get; set; }
  public string CarrierName { get; set; } = string.Empty;
  public bool CarrierIsActive { get; set; }
  public int CarrierPlusDesiCost { get; set; }


  public ICollection<Order> Orders { get; set; } = new List<Order>();
  public ICollection<CarrierConfiguration> CarrierConfigurations { get; set; } = new List<CarrierConfiguration>();
}
