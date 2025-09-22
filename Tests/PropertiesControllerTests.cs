using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using Property.Api.Controllers;
using Property.Api.DTOs;
using Property.Api.Services;

namespace Property.Api.Tests;

[TestFixture]
public class PropertiesControllerTests
{
    private Mock<IPropertyService> _mockPropertyService;
    private Mock<ILogger<PropertiesController>> _mockLogger;
    private PropertiesController _controller;

    [SetUp]
    public void Setup()
    {
        _mockPropertyService = new Mock<IPropertyService>();
        _mockLogger = new Mock<ILogger<PropertiesController>>();
        _controller = new PropertiesController(_mockPropertyService.Object, _mockLogger.Object);
    }

    [Test]
    public async Task GetAllProperties_ShouldReturnOkWithProperties()
    {
        // Arrange
        var properties = new List<PropertyDTO>
        {
            new PropertyDTO { Id = "1", Name = "Casa 1", PriceProperty = 100000 },
            new PropertyDTO { Id = "2", Name = "Casa 2", PriceProperty = 200000 }
        };

        _mockPropertyService.Setup(s => s.GetAllPropertiesAsync()).ReturnsAsync(properties);

        // Act
        var result = await _controller.GetAllProperties();

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        okResult!.Value.Should().BeEquivalentTo(properties);
        _mockPropertyService.Verify(s => s.GetAllPropertiesAsync(), Times.Once);
    }

    [Test]
    public async Task GetAllProperties_WhenServiceThrowsException_ShouldReturnInternalServerError()
    {
        // Arrange
        _mockPropertyService.Setup(s => s.GetAllPropertiesAsync())
                           .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _controller.GetAllProperties();

        // Assert
        result.Result.Should().BeOfType<ObjectResult>();
        var objectResult = result.Result as ObjectResult;
        objectResult!.StatusCode.Should().Be(500);
        objectResult.Value.Should().Be("An error occurred while processing your request");
    }

    [Test]
    public async Task GetProperty_WithValidId_ShouldReturnOkWithProperty()
    {
        // Arrange
        var id = "507f1f77bcf86cd799439011";
        var property = new PropertyDTO { Id = id, Name = "Casa Test", PriceProperty = 150000 };

        _mockPropertyService.Setup(s => s.GetPropertyByIdAsync(id)).ReturnsAsync(property);

        // Act
        var result = await _controller.GetProperty(id);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        okResult!.Value.Should().BeEquivalentTo(property);
        _mockPropertyService.Verify(s => s.GetPropertyByIdAsync(id), Times.Once);
    }

    [Test]
    public async Task GetProperty_WithNullId_ShouldReturnBadRequest()
    {
        // Arrange
        string? id = null;

        // Act
        var result = await _controller.GetProperty(id!);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = result.Result as BadRequestObjectResult;
        badRequestResult!.Value.Should().Be("Property ID is required");
        _mockPropertyService.Verify(s => s.GetPropertyByIdAsync(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public async Task GetProperty_WithEmptyId_ShouldReturnBadRequest()
    {
        // Arrange
        var id = "";

        // Act
        var result = await _controller.GetProperty(id);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = result.Result as BadRequestObjectResult;
        badRequestResult!.Value.Should().Be("Property ID is required");
        _mockPropertyService.Verify(s => s.GetPropertyByIdAsync(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public async Task GetProperty_WithNonExistingId_ShouldReturnNotFound()
    {
        // Arrange
        var id = "507f1f77bcf86cd799439011";
        _mockPropertyService.Setup(s => s.GetPropertyByIdAsync(id)).ReturnsAsync((PropertyDTO?)null);

        // Act
        var result = await _controller.GetProperty(id);

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
        var notFoundResult = result.Result as NotFoundObjectResult;
        notFoundResult!.Value.Should().Be($"Property with ID {id} not found");
        _mockPropertyService.Verify(s => s.GetPropertyByIdAsync(id), Times.Once);
    }

    [Test]
    public async Task GetProperty_WhenServiceThrowsException_ShouldReturnInternalServerError()
    {
        // Arrange
        var id = "507f1f77bcf86cd799439011";
        _mockPropertyService.Setup(s => s.GetPropertyByIdAsync(id))
                           .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _controller.GetProperty(id);

        // Assert
        result.Result.Should().BeOfType<ObjectResult>();
        var objectResult = result.Result as ObjectResult;
        objectResult!.StatusCode.Should().Be(500);
        objectResult.Value.Should().Be("An error occurred while processing your request");
    }

    [Test]
    public async Task SearchProperties_WithValidFilters_ShouldReturnOkWithProperties()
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

        var properties = new List<PropertyDTO>
        {
            new PropertyDTO { Id = "1", Name = "Casa Test", PriceProperty = 150000 },
            new PropertyDTO { Id = "2", Name = "Casa Moderna", PriceProperty = 250000 }
        };

        _mockPropertyService.Setup(s => s.SearchPropertyAsync(filters)).ReturnsAsync(properties);

        // Act
        var result = await _controller.SearchProperties(filters);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        okResult!.Value.Should().BeEquivalentTo(properties);
        _mockPropertyService.Verify(s => s.SearchPropertyAsync(filters), Times.Once);
    }

    [Test]
    public async Task SearchProperties_WithInvalidModelState_ShouldReturnBadRequest()
    {
        // Arrange
        var filters = new PropertyFilterDTO
        {
            MinPrice = -100, // Invalid value
            PageSize = 0     // Invalid value
        };

        _controller.ModelState.AddModelError("MinPrice", "MinPrice must be greater than 0");
        _controller.ModelState.AddModelError("PageSize", "PageSize must be between 1 and 100");

        // Act
        var result = await _controller.SearchProperties(filters);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = result.Result as BadRequestObjectResult;
        badRequestResult!.Value.Should().NotBeNull();
        _mockPropertyService.Verify(s => s.SearchPropertyAsync(It.IsAny<PropertyFilterDTO>()), Times.Never);
    }

    [Test]
    public async Task SearchProperties_WhenServiceThrowsArgumentException_ShouldReturnBadRequest()
    {
        // Arrange
        var filters = new PropertyFilterDTO
        {
            MinPrice = 300000,
            MaxPrice = 100000 // MinPrice > MaxPrice
        };

        _mockPropertyService.Setup(s => s.SearchPropertyAsync(filters))
                           .ThrowsAsync(new ArgumentException("MinPrice cannot be greater than MaxPrice"));

        // Act
        var result = await _controller.SearchProperties(filters);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = result.Result as BadRequestObjectResult;
        badRequestResult!.Value.Should().Be("MinPrice cannot be greater than MaxPrice");
        _mockPropertyService.Verify(s => s.SearchPropertyAsync(filters), Times.Once);
    }

    [Test]
    public async Task SearchProperties_WhenServiceThrowsException_ShouldReturnInternalServerError()
    {
        // Arrange
        var filters = new PropertyFilterDTO();
        _mockPropertyService.Setup(s => s.SearchPropertyAsync(filters))
                           .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _controller.SearchProperties(filters);

        // Assert
        result.Result.Should().BeOfType<ObjectResult>();
        var objectResult = result.Result as ObjectResult;
        objectResult!.StatusCode.Should().Be(500);
        objectResult.Value.Should().Be("An error occurred while processing your request");
    }

    [Test]
    public async Task CreateProperty_WithValidData_ShouldReturnCreated()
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

        var createdProperty = new PropertyDTO
        {
            Id = "507f1f77bcf86cd799439011",
            IdOwner = createDto.IdOwner,
            Name = createDto.Name,
            AddressProperty = createDto.AddressProperty,
            PriceProperty = createDto.PriceProperty,
            Image = createDto.Image
        };

        _mockPropertyService.Setup(s => s.CreatePropertyAsync(createDto)).ReturnsAsync(createdProperty);

        // Act
        var result = await _controller.CreateProperty(createDto);

        // Assert
        result.Result.Should().BeOfType<CreatedAtActionResult>();
        var createdAtResult = result.Result as CreatedAtActionResult;
        createdAtResult!.Value.Should().BeEquivalentTo(createdProperty);
        createdAtResult.ActionName.Should().Be(nameof(_controller.GetProperty));
        createdAtResult.RouteValues!["id"].Should().Be(createdProperty.Id);
        _mockPropertyService.Verify(s => s.CreatePropertyAsync(createDto), Times.Once);
    }

    [Test]
    public async Task CreateProperty_WithInvalidModelState_ShouldReturnBadRequest()
    {
        // Arrange
        var createDto = new CreatePropertyDTO
        {
            IdOwner = "", // Required field is empty
            Name = "",    // Required field is empty
            PriceProperty = -100 // Invalid value
        };

        _controller.ModelState.AddModelError("IdOwner", "IdOwner is required");
        _controller.ModelState.AddModelError("Name", "Name is required");
        _controller.ModelState.AddModelError("PriceProperty", "PriceProperty must be greater than 0");

        // Act
        var result = await _controller.CreateProperty(createDto);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = result.Result as BadRequestObjectResult;
        badRequestResult!.Value.Should().NotBeNull();
        _mockPropertyService.Verify(s => s.CreatePropertyAsync(It.IsAny<CreatePropertyDTO>()), Times.Never);
    }

    [Test]
    public async Task CreateProperty_WhenServiceThrowsException_ShouldReturnInternalServerError()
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

        _mockPropertyService.Setup(s => s.CreatePropertyAsync(createDto))
                           .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _controller.CreateProperty(createDto);

        // Assert
        result.Result.Should().BeOfType<ObjectResult>();
        var objectResult = result.Result as ObjectResult;
        objectResult!.StatusCode.Should().Be(500);
        objectResult.Value.Should().Be("An error occurred while processing your request");
    }

    [Test]
    public async Task UpdateProperty_WithValidIdAndData_ShouldReturnOkWithUpdatedProperty()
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

        var updatedProperty = new PropertyDTO
        {
            Id = id,
            IdOwner = updateDto.IdOwner,
            Name = updateDto.Name,
            AddressProperty = updateDto.AddressProperty,
            PriceProperty = updateDto.PriceProperty,
            Image = updateDto.Image
        };

        _mockPropertyService.Setup(s => s.UpdatePropertyAsync(id, updateDto)).ReturnsAsync(updatedProperty);

        // Act
        var result = await _controller.UpdateProperty(id, updateDto);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        okResult!.Value.Should().BeEquivalentTo(updatedProperty);
        _mockPropertyService.Verify(s => s.UpdatePropertyAsync(id, updateDto), Times.Once);
    }

    [Test]
    public async Task UpdateProperty_WithNullId_ShouldReturnBadRequest()
    {
        // Arrange
        string? id = null;
        var updateDto = new CreatePropertyDTO();

        // Act
        var result = await _controller.UpdateProperty(id!, updateDto);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = result.Result as BadRequestObjectResult;
        badRequestResult!.Value.Should().Be("Property ID is required");
        _mockPropertyService.Verify(s => s.UpdatePropertyAsync(It.IsAny<string>(), It.IsAny<CreatePropertyDTO>()), Times.Never);
    }

    [Test]
    public async Task UpdateProperty_WithNonExistingId_ShouldReturnNotFound()
    {
        // Arrange
        var id = "507f1f77bcf86cd799439011";
        var updateDto = new CreatePropertyDTO();
        _mockPropertyService.Setup(s => s.UpdatePropertyAsync(id, updateDto)).ReturnsAsync((PropertyDTO?)null);

        // Act
        var result = await _controller.UpdateProperty(id, updateDto);

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
        var notFoundResult = result.Result as NotFoundObjectResult;
        notFoundResult!.Value.Should().Be($"Property with ID {id} not found");
        _mockPropertyService.Verify(s => s.UpdatePropertyAsync(id, updateDto), Times.Once);
    }

    [Test]
    public async Task UpdateProperty_WhenServiceThrowsException_ShouldReturnInternalServerError()
    {
        // Arrange
        var id = "507f1f77bcf86cd799439011";
        var updateDto = new CreatePropertyDTO();
        _mockPropertyService.Setup(s => s.UpdatePropertyAsync(id, updateDto))
                           .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _controller.UpdateProperty(id, updateDto);

        // Assert
        result.Result.Should().BeOfType<ObjectResult>();
        var objectResult = result.Result as ObjectResult;
        objectResult!.StatusCode.Should().Be(500);
        objectResult.Value.Should().Be("An error occurred while processing your request");
    }

    [Test]
    public async Task DeleteProperty_WithValidId_ShouldReturnNoContent()
    {
        // Arrange
        var id = "507f1f77bcf86cd799439011";
        _mockPropertyService.Setup(s => s.DeletePropertyAsync(id)).ReturnsAsync(true);

        // Act
        var result = await _controller.DeleteProperty(id);

        // Assert
        result.Should().BeOfType<NoContentResult>();
        _mockPropertyService.Verify(s => s.DeletePropertyAsync(id), Times.Once);
    }

    [Test]
    public async Task DeleteProperty_WithNullId_ShouldReturnBadRequest()
    {
        // Arrange
        string? id = null;

        // Act
        var result = await _controller.DeleteProperty(id!);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = result as BadRequestObjectResult;
        badRequestResult!.Value.Should().Be("Property ID is required");
        _mockPropertyService.Verify(s => s.DeletePropertyAsync(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public async Task DeleteProperty_WithNonExistingId_ShouldReturnNotFound()
    {
        // Arrange
        var id = "507f1f77bcf86cd799439011";
        _mockPropertyService.Setup(s => s.DeletePropertyAsync(id)).ReturnsAsync(false);

        // Act
        var result = await _controller.DeleteProperty(id);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
        var notFoundResult = result as NotFoundObjectResult;
        notFoundResult!.Value.Should().Be($"Property with ID {id} not found");
        _mockPropertyService.Verify(s => s.DeletePropertyAsync(id), Times.Once);
    }

    [Test]
    public async Task DeleteProperty_WhenServiceThrowsException_ShouldReturnInternalServerError()
    {
        // Arrange
        var id = "507f1f77bcf86cd799439011";
        _mockPropertyService.Setup(s => s.DeletePropertyAsync(id))
                           .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _controller.DeleteProperty(id);

        // Assert
        result.Should().BeOfType<ObjectResult>();
        var objectResult = result as ObjectResult;
        objectResult!.StatusCode.Should().Be(500);
        objectResult.Value.Should().Be("An error occurred while processing your request");
    }
}
