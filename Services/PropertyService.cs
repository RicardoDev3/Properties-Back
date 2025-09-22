using AutoMapper;
using Property.Api.DTOs;
using Property.Api.Models;
using Property.Api.Repositories;

namespace Property.Api.Services;

public class PropertyService : IPropertyService
{
    private readonly IPropertyRepository _propertyRepository;
    private readonly IMapper _mapper;

    public PropertyService(IPropertyRepository propertyRepository, IMapper mapper)
    {
        _propertyRepository = propertyRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<PropertyDTO>> GetAllPropertiesAsync()
    {
        var properties = await _propertyRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<PropertyDTO>>(properties);
    }

    public async Task<PropertyDTO?> GetPropertyByIdAsync(string id)
    {
        var property = await _propertyRepository.GetByIdAsync(id);
        return property != null ? _mapper.Map<PropertyDTO>(property) : null;
    }

    public async Task<IEnumerable<PropertyDTO>> SearchPropertyAsync(PropertyFilterDTO filters)
    {
        // Validar rango de precios
        if (filters.MinPrice.HasValue && filters.MaxPrice.HasValue && 
            filters.MinPrice > filters.MaxPrice)
        {
            throw new ArgumentException("MinPrice cannot be greater than MaxPrice");
        }

        var properties = await _propertyRepository.SearchAsync(
            filters.Name,
            filters.Address,
            filters.MinPrice,
            filters.MaxPrice
        );

        // Aplicar paginación
        var pagedProperties = properties
            .Skip((filters.PageNumber - 1) * filters.PageSize)
            .Take(filters.PageSize);

        return _mapper.Map<IEnumerable<PropertyDTO>>(pagedProperties);
    }

    public async Task<PropertyDTO> CreatePropertyAsync(CreatePropertyDTO createPropertyDto)
    {
        var property = _mapper.Map<PropertyEntity>(createPropertyDto);
        property.CreatedAt = DateTime.UtcNow;
        property.UpdatedAt = DateTime.UtcNow;

        var createdProperty = await _propertyRepository.CreateAsync(property);
        return _mapper.Map<PropertyDTO>(createdProperty);
    }

    public async Task<PropertyDTO?> UpdatePropertyAsync(string id, CreatePropertyDTO updatePropertyDto)
    {
        var existingProperty = await _propertyRepository.GetByIdAsync(id);
        if (existingProperty == null)
            return null;

        // Mapear los cambios manteniendo el ID y fechas
        _mapper.Map(updatePropertyDto, existingProperty);
        existingProperty.UpdatedAt = DateTime.UtcNow;

        var updatedProperty = await _propertyRepository.UpdateAsync(id, existingProperty);
        return updatedProperty != null ? _mapper.Map<PropertyDTO>(updatedProperty) : null;
    }

    public async Task<bool> DeletePropertyAsync(string id)
    {
        return await _propertyRepository.DeleteAsync(id);
    }
}