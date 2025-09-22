using System.ComponentModel.DataAnnotations;

namespace Property.Api.DTOs;

public class PropertyFilterDTO
{
    public string? Name { get; set; }
    public string? Address { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "El precio minimo debe ser mayor a 0.")]
    public decimal? MinPrice { get; set; }
    
    [Range(0, double.MaxValue, ErrorMessage = "El precio maximo debe ser mayor a 0.")]
    public decimal? MaxPrice { get; set; }
    
    [Range(1, int.MaxValue, ErrorMessage = "El numero de pagina debe ser mayor a 0")]
    public int PageNumber { get; set; } = 1;
    
    [Range(1, 100, ErrorMessage = "El tamaño de pagina debe estar entre 1 y 100")]
    public int PageSize { get; set; } = 10;
}