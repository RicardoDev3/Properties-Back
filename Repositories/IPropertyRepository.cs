using Property.Api.Models;

namespace Property.Api.Repositories;

public interface IPropertyRepository
{
    Task<IEnumerable<PropertyEntity>> GetAllAsync();
    Task<PropertyEntity?> GetByIdAsync(string id);
    Task<IEnumerable<PropertyEntity>> SearchAsync(string? name, string? address, decimal? minPrice, decimal? maxPrice);
    Task<PropertyEntity> CreateAsync(PropertyEntity property);
    Task<PropertyEntity?> UpdateAsync(string id, PropertyEntity property);
    Task<bool> DeleteAsync(string id);
}