using Microsoft.AspNetCore.Mvc;
using Property.Api.DTOs;
using Property.Api.Services;

namespace Property.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PropertiesController : ControllerBase
{
    private readonly IPropertyService _propertyService;
    private readonly ILogger<PropertiesController> _logger;

    public PropertiesController(IPropertyService propertyService, ILogger<PropertiesController> logger)
    {
        _propertyService = propertyService;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene todas las propiedades
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PropertyDTO>>> GetAllProperties()
    {
        try
        {
            var properties = await _propertyService.GetAllPropertiesAsync();
            return Ok(properties);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting all properties");
            return StatusCode(500, "An error occurred while processing your request");
        }
    }

    /// <summary>
    /// Obtiene una propiedad por ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<PropertyDTO>> GetProperty(string id)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest("Property ID is required");

            var property = await _propertyService.GetPropertyByIdAsync(id);
            
            if (property == null)
                return NotFound($"Property with ID {id} not found");

            return Ok(property);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting property with ID {PropertyId}", id);
            return StatusCode(500, "An error occurred while processing your request");
        }
    }

    /// <summary>
    /// Busca propiedades con filtros
    /// </summary>
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<PropertyDTO>>> SearchProperties([FromQuery] PropertyFilterDTO filters)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var properties = await _propertyService.SearchPropertyAsync(filters);
            return Ok(properties);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid search parameters provided");
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while searching properties");
            return StatusCode(500, "An error occurred while processing your request");
        }
    }

    /// <summary>
    /// Crea una nueva propiedad
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<PropertyDTO>> CreateProperty(CreatePropertyDTO createPropertyDto)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var property = await _propertyService.CreatePropertyAsync(createPropertyDto);
            return CreatedAtAction(nameof(GetProperty), new { id = property.Id }, property);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating property");
            return StatusCode(500, "An error occurred while processing your request");
        }
    }

    /// <summary>
    /// Actualiza una propiedad existente
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<PropertyDTO>> UpdateProperty(string id, CreatePropertyDTO updatePropertyDto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest("Property ID is required");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var property = await _propertyService.UpdatePropertyAsync(id, updatePropertyDto);
            
            if (property == null)
                return NotFound($"Property with ID {id} not found");

            return Ok(property);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating property with ID {PropertyId}", id);
            return StatusCode(500, "An error occurred while processing your request");
        }
    }

    /// <summary>
    /// Elimina una propiedad
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProperty(string id)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest("Property ID is required");

            var result = await _propertyService.DeletePropertyAsync(id);
            
            if (!result)
                return NotFound($"Property with ID {id} not found");

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while deleting property with ID {PropertyId}", id);
            return StatusCode(500, "An error occurred while processing your request");
        }
    }
}