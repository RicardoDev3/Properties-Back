using System.ComponentModel.DataAnnotations;

namespace Property.Api.DTOs;

public class CreatePropertyDTO
{
    [Required(ErrorMessage = "El IdOwner es Obligatorio.")]
    [StringLength(50, ErrorMessage = "El IdOwner no puede exceder de los 50 caracteres.")]
    public string IdOwner { get; set; } = string.Empty;

    [Required(ErrorMessage = "El Nombre es Obligatorio.")]
    [StringLength(200, ErrorMessage = "El Nombre no puede exceder de los 200 caracteres.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "La Direccion es obligatoria.")]
    [StringLength(300, ErrorMessage = "La Direccion no puede exceder de los 300 caracteres.")]
    public string AddressProperty { get; set; } = string.Empty;

    [Required(ErrorMessage = "El precio es obligatorio.")]
    [Range(0, long.MaxValue, ErrorMessage = "El precio debe ser mayor a 0.")]
    public long PriceProperty { get; set; }

    [Required(ErrorMessage = "El URL de la imagen es obligatorio.")]
    [Url(ErrorMessage = "El URL de la imagen no es valido.")]
    public string Image { get; set; } = string.Empty;
}