using Property.Api.DTOs;

namespace Property.Api.Services;

public interface IPropertyService
{
    Task<IEnumerable<PropertyDTO>> GetAllPropertiesAsync();
    Task<PropertyDTO?> GetPropertyByIdAsync(string id);
    Task<IEnumerable<PropertyDTO>> SearchPropertyAsync(PropertyFilterDTO filters);
    Task<PropertyDTO> CreatePropertyAsync(CreatePropertyDTO createPropertyDto);
    Task<PropertyDTO?> UpdatePropertyAsync(string id, CreatePropertyDTO updatePropertyDto);
    Task<bool> DeletePropertyAsync(string id);
}