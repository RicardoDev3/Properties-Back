namespace Property.Api.DTOs;

public class PropertyDTO
{
    public string? Id { get; set; }
    public string IdOwner { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string AddressProperty { get; set; } = string.Empty;
    public long PriceProperty { get; set; } // Cambiar a long
    public string Image { get; set; } = string.Empty;
}