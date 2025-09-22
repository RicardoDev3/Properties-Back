using MongoDB.Bson;
using MongoDB.Driver;
using Microsoft.Extensions.Options;
using Property.Api.Models;
using Property.Api.Settings;

namespace Property.Api.Repositories;

public class PropertyRepository : IPropertyRepository
{
    private readonly IMongoCollection<PropertyEntity> _properties;

    public PropertyRepository(IOptions<MongoDbSettings> settings)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        var database = client.GetDatabase(settings.Value.DatabaseName);
        _properties = database.GetCollection<PropertyEntity>(settings.Value.CollectionName);
    }

    public async Task<IEnumerable<PropertyEntity>> GetAllAsync()
    {
        return await _properties.Find(_ => true).ToListAsync();
    }

    public async Task<PropertyEntity?> GetByIdAsync(string id)
    {
        if (!ObjectId.TryParse(id, out _))
            return null;

        return await _properties.Find(p => p.Id == id).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<PropertyEntity>> SearchAsync(string? name, string? address, decimal? minPrice, decimal? maxPrice)
    {
        var filterBuilder = Builders<PropertyEntity>.Filter;
        var filters = new List<FilterDefinition<PropertyEntity>>();

        // Búsqueda por nombre (insensible a mayúsculas/minúsculas)
        if (!string.IsNullOrWhiteSpace(name))
        {
            filters.Add(filterBuilder.Regex(p => p.Name, new BsonRegularExpression(name, "i")));
        }

        // Búsqueda por dirección
        if (!string.IsNullOrWhiteSpace(address))
        {
            filters.Add(filterBuilder.Regex(p => p.AddressProperty, new BsonRegularExpression(address, "i")));
        }

        // Filtro por precio mínimo
        if (minPrice.HasValue)
        {
            filters.Add(filterBuilder.Gte(p => p.PriceProperty, minPrice.Value));
        }

        // Filtro por precio máximo
        if (maxPrice.HasValue)
        {
            filters.Add(filterBuilder.Lte(p => p.PriceProperty, maxPrice.Value));
        }

        var combinedFilter = filters.Count > 0 
            ? filterBuilder.And(filters) 
            : filterBuilder.Empty;

        return await _properties
            .Find(combinedFilter)
            .SortBy(p => p.PriceProperty)
            .ToListAsync();
    }

    public async Task<PropertyEntity> CreateAsync(PropertyEntity property)
    {
        await _properties.InsertOneAsync(property);
        return property;
    }

    public async Task<PropertyEntity?> UpdateAsync(string id, PropertyEntity property)
    {
        if (!ObjectId.TryParse(id, out _))
            return null;

        property.Id = id;
        var result = await _properties.ReplaceOneAsync(p => p.Id == id, property);
        
        return result.ModifiedCount > 0 ? property : null;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        if (!ObjectId.TryParse(id, out _))
            return false;

        var result = await _properties.DeleteOneAsync(p => p.Id == id);
        return result.DeletedCount > 0;
    }
}