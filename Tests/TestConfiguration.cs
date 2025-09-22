using AutoMapper;
using NUnit.Framework;
using Property.Api.Mappings;

namespace Property.Api.Tests;

/// <summary>
/// Configuración base para los tests que requieren AutoMapper
/// </summary>
[SetUpFixture]
public class TestConfiguration
{
    public static IMapper Mapper { get; private set; } = null!;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        var configuration = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<PropertyMappingProfile>();
        });

        Mapper = configuration.CreateMapper();
    }
}
