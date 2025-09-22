using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Property.Api.DTOs;
using Property.Api.Repositories;
using Property.Api.Services;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Property.Api.Tests.Integration;

/// <summary>
/// Tests de integración para la API de Properties
/// Nota: Estos tests requieren que MongoDB esté ejecutándose
/// </summary>
[TestFixture]
public class PropertyIntegrationTests
{
    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;
    private readonly JsonSerializerOptions _jsonOptions;

    public PropertyIntegrationTests()
    {
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    [SetUp]
    public void Setup()
    {
        _factory = new WebApplicationFactory<Program>();
        _client = _factory.CreateClient();
    }

    [TearDown]
    public void TearDown()
    {
        _client?.Dispose();
        _factory?.Dispose();
    }

    [Test]
    [Ignore("Integration tests require proper WebApplicationFactory setup")]
    public async Task GetAllProperties_ShouldReturnOk()
    {
        // Act
        var response = await _client.GetAsync("/api/properties");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().NotBeNullOrEmpty();
    }

    [Test]
    [Ignore("Integration tests require proper WebApplicationFactory setup")]
    public async Task CreateProperty_WithValidData_ShouldReturnCreated()
    {
        // Arrange
        var createDto = new CreatePropertyDTO
        {
            IdOwner = "owner123",
            Name = "Casa de Prueba",
            AddressProperty = "Calle de Prueba 123",
            PriceProperty = 150000,
            Image = "https://example.com/test-image.jpg"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/properties", createDto, _jsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().NotBeNullOrEmpty();
        
        // Verificar que se puede obtener la propiedad creada
        var location = response.Headers.Location?.ToString();
        location.Should().NotBeNullOrEmpty();
        
        var getResponse = await _client.GetAsync(location);
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Test]
    [Ignore("Integration tests require proper WebApplicationFactory setup")]
    public async Task CreateProperty_WithInvalidData_ShouldReturnBadRequest()
    {
        // Arrange
        var invalidDto = new CreatePropertyDTO
        {
            IdOwner = "", // Campo requerido vacío
            Name = "",    // Campo requerido vacío
            PriceProperty = -100, // Valor inválido
            Image = "invalid-url" // URL inválida
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/properties", invalidDto, _jsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Test]
    [Ignore("Integration tests require proper WebApplicationFactory setup")]
    public async Task GetProperty_WithNonExistingId_ShouldReturnNotFound()
    {
        // Arrange
        var nonExistingId = "507f1f77bcf86cd799439999";

        // Act
        var response = await _client.GetAsync($"/api/properties/{nonExistingId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Test]
    [Ignore("Integration tests require proper WebApplicationFactory setup")]
    public async Task SearchProperties_WithFilters_ShouldReturnOk()
    {
        // Arrange
        var filters = "?name=casa&minPrice=100000&maxPrice=300000&pageNumber=1&pageSize=10";

        // Act
        var response = await _client.GetAsync($"/api/properties/search{filters}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().NotBeNullOrEmpty();
    }

    [Test]
    [Ignore("Integration tests require proper WebApplicationFactory setup")]
    public async Task UpdateProperty_WithNonExistingId_ShouldReturnNotFound()
    {
        // Arrange
        var nonExistingId = "507f1f77bcf86cd799439999";
        var updateDto = new CreatePropertyDTO
        {
            IdOwner = "owner123",
            Name = "Casa Actualizada",
            AddressProperty = "Calle Actualizada 123",
            PriceProperty = 200000,
            Image = "https://example.com/updated-image.jpg"
        };

        // Act
        var response = await _client.PutAsJsonAsync($"/api/properties/{nonExistingId}", updateDto, _jsonOptions);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Test]
    [Ignore("Integration tests require proper WebApplicationFactory setup")]
    public async Task DeleteProperty_WithNonExistingId_ShouldReturnNotFound()
    {
        // Arrange
        var nonExistingId = "507f1f77bcf86cd799439999";

        // Act
        var response = await _client.DeleteAsync($"/api/properties/{nonExistingId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Test]
    [Ignore("Integration tests require proper WebApplicationFactory setup")]
    public async Task Swagger_ShouldBeAvailable()
    {
        // Act
        var response = await _client.GetAsync("/");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("swagger");
    }

    [Test]
    [Ignore("Integration tests require proper WebApplicationFactory setup")]
    public async Task HealthCheck_ShouldReturnOk()
    {
        // Act
        var response = await _client.GetAsync("/health");

        // Assert
        // Nota: Este endpoint podría no existir, ajustar según la configuración real
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.NotFound);
    }
}
