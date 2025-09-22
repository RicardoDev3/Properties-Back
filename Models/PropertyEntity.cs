using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Property.Api.Models;

public class PropertyEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("idOwner")]
    public string IdOwner { get; set; } = string.Empty;

    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("addressProperty")]
    public string AddressProperty { get; set; } = string.Empty;

    [BsonElement("priceProperty")]
    public long PriceProperty { get; set; } // Cambiar a long

    [BsonElement("image")]
    public string Image { get; set; } = string.Empty;

    [BsonElement("createdAt")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("updatedAt")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}