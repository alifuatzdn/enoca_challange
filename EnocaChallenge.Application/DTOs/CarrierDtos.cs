namespace EnocaChallenge.Application.DTOs;

public class CarrierDto
{
  public int CarrierId { get; set; }
  public string CarrierName { get; set; } = string.Empty;
  public bool CarrierIsActive { get; set; }
  public int CarrierPlusDesiCost { get; set; }
}

public class CarrierCreateDto
{
  public string CarrierName { get; set; } = string.Empty;
  public bool CarrierIsActive { get; set; }
  public int CarrierPlusDesiCost { get; set; }
}

public class CarrierUpdateDto
{
  public int CarrierId { get; set; }
  public string CarrierName { get; set; } = string.Empty;
  public bool CarrierIsActive { get; set; }
  public int CarrierPlusDesiCost { get; set; }
}