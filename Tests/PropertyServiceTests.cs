using AutoMapper;
using FluentAssertions;
using Moq;
using NUnit.Framework;
using Property.Api.DTOs;
using Property.Api.Models;
using Property.Api.Repositories;
using Property.Api.Services;

namespace Property.Api.Tests;

[TestFixture]
public class PropertyServiceTests
{
    private Mock<IPropertyRepository> _mockRepository;
    private Mock<IMapper> _mockMapper;
    private PropertyService _propertyService;

    [SetUp]
    public void Setup()
    {
        _mockRepository = new Mock<IPropertyRepository>();
        _mockMapper = new Mock<IMapper>();
        _propertyService = new PropertyService(_mockRepository.Object, _mockMapper.Object);
    }

    [Test]
    public async Task GetAllPropertiesAsync_ShouldReturnAllProperties()
    {
        // Arrange
        var propertyEntities = new List<PropertyEntity>
        {
            new PropertyEntity { Id = "1", Name = "Casa 1", PriceProperty = 100000 },
            new PropertyEntity { Id = "2", Name = "Casa 2", PriceProperty = 200000 }
        };

        var propertyDtos = new List<PropertyDTO>
        {
            new PropertyDTO { Id = "1", Name = "Casa 1", PriceProperty = 100000 },
            new PropertyDTO { Id = "2", Name = "Casa 2", PriceProperty = 200000 }
        };

        _mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(propertyEntities);
        _mockMapper.Setup(m => m.Map<IEnumerable<PropertyDTO>>(propertyEntities)).Returns(propertyDtos);

        // Act
        var result = await _propertyService.GetAllPropertiesAsync();

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result.Should().BeEquivalentTo(propertyDtos);
        _mockRepository.Verify(r => r.GetAllAsync(), Times.Once);
        _mockMapper.Verify(m => m.Map<IEnumerable<PropertyDTO>>(propertyEntities), Times.Once);
    }

    [Test]
    public async Task GetPropertyByIdAsync_WithValidId_ShouldReturnProperty()
    {
        // Arrange
        var id = "507f1f77bcf86cd799439011";
        var propertyEntity = new PropertyEntity { Id = id, Name = "Casa Test", PriceProperty = 150000 };
        var propertyDto = new PropertyDTO { Id = id, Name = "Casa Test", PriceProperty = 150000 };

        _mockRepository.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(propertyEntity);
        _mockMapper.Setup(m => m.Map<PropertyDTO>(propertyEntity)).Returns(propertyDto);

        // Act
        var result = await _propertyService.GetPropertyByIdAsync(id);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(propertyDto);
        _mockRepository.Verify(r => r.GetByIdAsync(id), Times.Once);
        _mockMapper.Verify(m => m.Map<PropertyDTO>(propertyEntity), Times.Once);
    }

    [Test]
    public async Task GetPropertyByIdAsync_WithInvalidId_ShouldReturnNull()
    {
        // Arrange
        var id = "507f1f77bcf86cd799439011";
        _mockRepository.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((PropertyEntity?)null);

        // Act
        var result = await _propertyService.GetPropertyByIdAsync(id);

        // Assert
        result.Should().BeNull();
        _mockRepository.Verify(r => r.GetByIdAsync(id), Times.Once);
        _mockMapper.Verify(m => m.Map<PropertyDTO>(It.IsAny<PropertyEntity>()), Times.Never);
    }

    [Test]
    public async Task SearchPropertyAsync_WithValidFilters_ShouldReturnFilteredProperties()
    {
        // Arrange
        var filters = new PropertyFilterDTO
        {
            Name = "Casa",
            MinPrice = 100000,
            MaxPrice = 300000,
            PageNumber = 1,
            PageSize = 10
        };

        var propertyEntities = new List<PropertyEntity>
        {
            new PropertyEntity { Id = "1", Name = "Casa Test", PriceProperty = 150000 },
            new PropertyEntity { Id = "2", Name = "Casa Moderna", PriceProperty = 250000 }
        };

        var propertyDtos = new List<PropertyDTO>
        {
            new PropertyDTO { Id = "1", Name = "Casa Test", PriceProperty = 150000 },
            new PropertyDTO { Id = "2", Name = "Casa Moderna", PriceProperty = 250000 }
        };

        _mockRepository.Setup(r => r.SearchAsync(filters.Name, filters.Address, filters.MinPrice, filters.MaxPrice))
                      .ReturnsAsync(propertyEntities);
        _mockMapper.Setup(m => m.Map<IEnumerable<PropertyDTO>>(It.IsAny<IEnumerable<PropertyEntity>>()))
                  .Returns(propertyDtos);

        // Act
        var result = await _propertyService.SearchPropertyAsync(filters);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result.Should().BeEquivalentTo(propertyDtos);
        _mockRepository.Verify(r => r.SearchAsync(filters.Name, filters.Address, filters.MinPrice, filters.MaxPrice), Times.Once);
    }

    [Test]
    public async Task SearchPropertyAsync_WithInvalidPriceRange_ShouldThrowArgumentException()
    {
        // Arrange
        var filters = new PropertyFilterDTO
        {
            MinPrice = 300000,
            MaxPrice = 100000, // MinPrice > MaxPrice
            PageNumber = 1,
            PageSize = 10
        };

        // Act & Assert
        var act = async () => await _propertyService.SearchPropertyAsync(filters);
        await act.Should().ThrowAsync<ArgumentException>()
                 .WithMessage("*MinPrice cannot be greater than MaxPrice*");
        
        _mockRepository.Verify(r => r.SearchAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<decimal?>(), It.IsAny<decimal?>()), Times.Never);
    }

    [Test]
    public async Task SearchPropertyAsync_WithPagination_ShouldReturnCorrectPage()
    {
        // Arrange
        var filters = new PropertyFilterDTO
        {
            PageNumber = 2,
            PageSize = 2
        };

        var allProperties = new List<PropertyEntity>
        {
            new PropertyEntity { Id = "1", Name = "Casa 1" },
            new PropertyEntity { Id = "2", Name = "Casa 2" },
            new PropertyEntity { Id = "3", Name = "Casa 3" },
            new PropertyEntity { Id = "4", Name = "Casa 4" },
            new PropertyEntity { Id = "5", Name = "Casa 5" }
        };

        var expectedPage = allProperties.Skip(2).Take(2); // Skip 2, take 2 for page 2
        var expectedDtos = new List<PropertyDTO>
        {
            new PropertyDTO { Id = "3", Name = "Casa 3" },
            new PropertyDTO { Id = "4", Name = "Casa 4" }
        };

        _mockRepository.Setup(r => r.SearchAsync(null, null, null, null)).ReturnsAsync(allProperties);
        _mockMapper.Setup(m => m.Map<IEnumerable<PropertyDTO>>(It.IsAny<IEnumerable<PropertyEntity>>()))
                  .Returns(expectedDtos);

        // Act
        var result = await _propertyService.SearchPropertyAsync(filters);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        _mockRepository.Verify(r => r.SearchAsync(null, null, null, null), Times.Once);
    }

    [Test]
    public async Task CreatePropertyAsync_ShouldCreateAndReturnProperty()
    {
        // Arrange
        var createDto = new CreatePropertyDTO
        {
            IdOwner = "owner123",
            Name = "Nueva Casa",
            AddressProperty = "Calle Test 123",
            PriceProperty = 200000,
            Image = "https://example.com/image.jpg"
        };

        var propertyEntity = new PropertyEntity
        {
            Id = "507f1f77bcf86cd799439011",
            IdOwner = createDto.IdOwner,
            Name = createDto.Name,
            AddressProperty = createDto.AddressProperty,
            PriceProperty = createDto.PriceProperty,
            Image = createDto.Image
        };

        var propertyDto = new PropertyDTO
        {
            Id = propertyEntity.Id,
            IdOwner = propertyEntity.IdOwner,
            Name = propertyEntity.Name,
            AddressProperty = propertyEntity.AddressProperty,
            PriceProperty = propertyEntity.PriceProperty,
            Image = propertyEntity.Image
        };

        _mockMapper.Setup(m => m.Map<PropertyEntity>(createDto)).Returns(propertyEntity);
        _mockRepository.Setup(r => r.CreateAsync(It.IsAny<PropertyEntity>())).ReturnsAsync(propertyEntity);
        _mockMapper.Setup(m => m.Map<PropertyDTO>(propertyEntity)).Returns(propertyDto);

        // Act
        var result = await _propertyService.CreatePropertyAsync(createDto);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(propertyDto);
        _mockMapper.Verify(m => m.Map<PropertyEntity>(createDto), Times.Once);
        _mockRepository.Verify(r => r.CreateAsync(It.IsAny<PropertyEntity>()), Times.Once);
        _mockMapper.Verify(m => m.Map<PropertyDTO>(propertyEntity), Times.Once);
    }

    [Test]
    public async Task UpdatePropertyAsync_WithExistingProperty_ShouldUpdateAndReturnProperty()
    {
        // Arrange
        var id = "507f1f77bcf86cd799439011";
        var updateDto = new CreatePropertyDTO
        {
            IdOwner = "owner123",
            Name = "Casa Actualizada",
            AddressProperty = "Calle Actualizada 123",
            PriceProperty = 250000,
            Image = "https://example.com/new-image.jpg"
        };

        var existingProperty = new PropertyEntity
        {
            Id = id,
            IdOwner = "owner123",
            Name = "Casa Original",
            AddressProperty = "Calle Original 123",
            PriceProperty = 200000,
            Image = "https://example.com/old-image.jpg",
            CreatedAt = DateTime.UtcNow.AddDays(-1),
            UpdatedAt = DateTime.UtcNow.AddDays(-1)
        };

        var updatedProperty = new PropertyEntity
        {
            Id = id,
            IdOwner = updateDto.IdOwner,
            Name = updateDto.Name,
            AddressProperty = updateDto.AddressProperty,
            PriceProperty = updateDto.PriceProperty,
            Image = updateDto.Image,
            CreatedAt = existingProperty.CreatedAt,
            UpdatedAt = DateTime.UtcNow
        };

        var propertyDto = new PropertyDTO
        {
            Id = id,
            IdOwner = updateDto.IdOwner,
            Name = updateDto.Name,
            AddressProperty = updateDto.AddressProperty,
            PriceProperty = updateDto.PriceProperty,
            Image = updateDto.Image
        };

        _mockRepository.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(existingProperty);
        _mockRepository.Setup(r => r.UpdateAsync(id, It.IsAny<PropertyEntity>())).ReturnsAsync(updatedProperty);
        _mockMapper.Setup(m => m.Map<PropertyDTO>(updatedProperty)).Returns(propertyDto);

        // Act
        var result = await _propertyService.UpdatePropertyAsync(id, updateDto);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(propertyDto);
        _mockRepository.Verify(r => r.GetByIdAsync(id), Times.Once);
        _mockRepository.Verify(r => r.UpdateAsync(id, It.IsAny<PropertyEntity>()), Times.Once);
        _mockMapper.Verify(m => m.Map<PropertyDTO>(updatedProperty), Times.Once);
    }

    [Test]
    public async Task UpdatePropertyAsync_WithNonExistingProperty_ShouldReturnNull()
    {
        // Arrange
        var id = "507f1f77bcf86cd799439011";
        var updateDto = new CreatePropertyDTO
        {
            IdOwner = "owner123",
            Name = "Casa Actualizada",
            AddressProperty = "Calle Actualizada 123",
            PriceProperty = 250000,
            Image = "https://example.com/new-image.jpg"
        };

        _mockRepository.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((PropertyEntity?)null);

        // Act
        var result = await _propertyService.UpdatePropertyAsync(id, updateDto);

        // Assert
        result.Should().BeNull();
        _mockRepository.Verify(r => r.GetByIdAsync(id), Times.Once);
        _mockRepository.Verify(r => r.UpdateAsync(It.IsAny<string>(), It.IsAny<PropertyEntity>()), Times.Never);
        _mockMapper.Verify(m => m.Map<PropertyDTO>(It.IsAny<PropertyEntity>()), Times.Never);
    }

    [Test]
    public async Task DeletePropertyAsync_WithExistingProperty_ShouldReturnTrue()
    {
        // Arrange
        var id = "507f1f77bcf86cd799439011";
        _mockRepository.Setup(r => r.DeleteAsync(id)).ReturnsAsync(true);

        // Act
        var result = await _propertyService.DeletePropertyAsync(id);

        // Assert
        result.Should().BeTrue();
        _mockRepository.Verify(r => r.DeleteAsync(id), Times.Once);
    }

    [Test]
    public async Task DeletePropertyAsync_WithNonExistingProperty_ShouldReturnFalse()
    {
        // Arrange
        var id = "507f1f77bcf86cd799439011";
        _mockRepository.Setup(r => r.DeleteAsync(id)).ReturnsAsync(false);

        // Act
        var result = await _propertyService.DeletePropertyAsync(id);

        // Assert
        result.Should().BeFalse();
        _mockRepository.Verify(r => r.DeleteAsync(id), Times.Once);
    }
}
