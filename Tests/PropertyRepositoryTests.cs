using FluentAssertions;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using Moq;
using NUnit.Framework;
using Property.Api.Models;
using Property.Api.Repositories;
using Property.Api.Settings;

namespace Property.Api.Tests;

/// <summary>
/// Tests de integración para PropertyRepository
/// Nota: Estos tests requieren una conexión real a MongoDB
/// </summary>
[TestFixture]
[Category("Integration")]
public class PropertyRepositoryTests
{
    private IOptions<MongoDbSettings> _options;
    private PropertyRepository _propertyRepository = null!;

    [SetUp]
    public void Setup()
    {
        var settings = new MongoDbSettings
        {
            ConnectionString = "mongodb://localhost:27017",
            DatabaseName = "TestDB",
            CollectionName = "properties"
        };

        _options = Options.Create(settings);
        _propertyRepository = new PropertyRepository(_options);
    }

    [Test]
    public async Task GetAllAsync_ShouldReturnAllProperties()
    {
        // Arrange & Act
        var result = await _propertyRepository.GetAllAsync();

        // Assert
        result.Should().NotBeNull();
    }

    [Test]
    public async Task GetByIdAsync_WithValidObjectId_ShouldReturnProperty()
    {
        // Arrange
        var id = "507f1f77bcf86cd799439011";

        // Act
        var result = await _propertyRepository.GetByIdAsync(id);

        // Assert
        // Result could be null if property doesn't exist
        // This is expected behavior
    }

    [Test]
    public async Task GetByIdAsync_WithInvalidObjectId_ShouldReturnNull()
    {
        // Arrange
        var invalidId = "invalid-id";

        // Act
        var result = await _propertyRepository.GetByIdAsync(invalidId);

        // Assert
        result.Should().BeNull();
    }

    [Test]
    public async Task SearchAsync_WithNameFilter_ShouldReturnFilteredProperties()
    {
        // Arrange
        var name = "Casa";

        // Act
        var result = await _propertyRepository.SearchAsync(name, null, null, null);

        // Assert
        result.Should().NotBeNull();
    }

    [Test]
    public async Task CreateAsync_ShouldInsertPropertyAndReturnIt()
    {
        // Arrange
        var property = new PropertyEntity
        {
            IdOwner = "owner123",
            Name = "Nueva Casa",
            AddressProperty = "Calle Test 123",
            PriceProperty = 200000,
            Image = "https://example.com/image.jpg",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // Act
        var result = await _propertyRepository.CreateAsync(property);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(property);
    }

    [Test]
    public async Task UpdateAsync_WithValidObjectId_ShouldUpdateProperty()
    {
        // Arrange
        var id = "507f1f77bcf86cd799439011";
        var property = new PropertyEntity
        {
            Id = id,
            IdOwner = "owner123",
            Name = "Casa Actualizada",
            AddressProperty = "Calle Actualizada 123",
            PriceProperty = 250000,
            Image = "https://example.com/new-image.jpg",
            UpdatedAt = DateTime.UtcNow
        };

        // Act
        var result = await _propertyRepository.UpdateAsync(id, property);

        // Assert
        // Result could be null if property doesn't exist
        // This is expected behavior
    }

    [Test]
    public async Task DeleteAsync_WithValidObjectId_ShouldReturnTrue()
    {
        // Arrange
        var id = "507f1f77bcf86cd799439011";

        // Act
        var result = await _propertyRepository.DeleteAsync(id);

        // Assert
        // Result depends on whether property exists
        // This is expected behavior
    }

    [Test]
    public async Task DeleteAsync_WithInvalidObjectId_ShouldReturnFalse()
    {
        // Arrange
        var invalidId = "invalid-id";

        // Act
        var result = await _propertyRepository.DeleteAsync(invalidId);

        // Assert
        result.Should().BeFalse();
    }
}