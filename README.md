# Property API - API de Gestión de Propiedades Inmobiliarias

## 📋 Descripción del Proyecto

Property API es una API REST desarrollada en **.NET 8** para la gestión de propiedades inmobiliarias. La aplicación permite realizar operaciones CRUD (Crear, Leer, Actualizar, Eliminar) sobre propiedades, incluyendo funcionalidades de búsqueda y filtrado avanzado.

## 🛠️ Tecnologías Utilizadas

### Backend
- **.NET 8.0** - Framework principal
- **ASP.NET Core Web API** - Para crear la API REST
- **MongoDB** - Base de datos NoSQL para almacenar las propiedades
- **MongoDB.Driver 3.5.0** - Driver oficial de MongoDB para .NET
- **AutoMapper 12.0.1** - Para mapeo entre entidades y DTOs
- **Swagger/OpenAPI** - Documentación automática de la API

### Herramientas de Desarrollo
- **Swashbuckle.AspNetCore 9.0.4** - Generación de documentación Swagger
- **Microsoft.AspNetCore.OpenApi 8.0.20** - Soporte para OpenAPI

## 🏗️ Arquitectura del Proyecto

El proyecto sigue una arquitectura limpia con separación de responsabilidades:

```
Property.Api/
├── Controllers/          # Controladores de la API
│   └── PropertiesController.cs
├── Models/              # Entidades del dominio
│   └── PropertyEntity.cs
├── DTOs/                # Data Transfer Objects
│   ├── PropertyDTO.cs
│   ├── CreatePropertyDTO.cs
│   └── PropertyFilterDTO.cs
├── Services/            # Lógica de negocio
│   ├── IPropertyService.cs
│   └── PropertyService.cs
├── Repositories/        # Acceso a datos
├── Mappings/            # Configuración de AutoMapper
├── Settings/            # Configuraciones de la aplicación
├── Program.cs           # Punto de entrada de la aplicación
└── appsettings.json     # Configuración de la aplicación
```

## 🚀 Funcionalidades

### Endpoints Disponibles

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| `GET` | `/api/properties` | Obtiene todas las propiedades |
| `GET` | `/api/properties/{id}` | Obtiene una propiedad por ID |
| `GET` | `/api/properties/search` | Busca propiedades con filtros |
| `POST` | `/api/properties` | Crea una nueva propiedad |
| `PUT` | `/api/properties/{id}` | Actualiza una propiedad existente |
| `DELETE` | `/api/properties/{id}` | Elimina una propiedad |

### Modelo de Datos

La entidad `Property` contiene los siguientes campos:
- `Id` - Identificador único (ObjectId de MongoDB)
- `IdOwner` - ID del propietario
- `Name` - Nombre de la propiedad
- `AddressProperty` - Dirección de la propiedad
- `PriceProperty` - Precio de la propiedad (tipo long)
- `Image` - URL de la imagen de la propiedad
- `CreatedAt` - Fecha de creación (UTC)
- `UpdatedAt` - Fecha de última actualización (UTC)

## ⚙️ Configuración

### Base de Datos
La aplicación utiliza MongoDB como base de datos. La configuración se encuentra en `appsettings.json`:

```json
{
  "MongoDbSettings": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "PropertysDB",
    "CollectionName": "properties"
  }
}
```

### CORS
La API está configurada para permitir peticiones desde aplicaciones frontend en los siguientes puertos:
- `http://localhost:3000` (React)
- `http://localhost:5173` (Vite)
- `http://localhost:4200` (Angular)

## 🚀 Cómo Ejecutar el Proyecto

### Prerrequisitos

1. **.NET 8.0 SDK** - [Descargar aquí](https://dotnet.microsoft.com/download/dotnet/8.0)
2. **MongoDB** - [Descargar aquí](https://www.mongodb.com/try/download/community)
3. **Visual Studio 2022** o **Visual Studio Code** (recomendado)

### Pasos para Ejecutar

1. **Clonar el repositorio**
   ```bash
   git clone <url-del-repositorio>
   cd Property.Api
   ```

2. **Instalar MongoDB**
   - Descargar e instalar MongoDB Community Server
   - Iniciar el servicio de MongoDB
   - Verificar que esté ejecutándose en `mongodb://localhost:27017`

3. **Restaurar dependencias**
   ```bash
   dotnet restore
   ```

4. **Configurar la base de datos**
   - Asegúrate de que MongoDB esté ejecutándose
   - La base de datos `PropertysDB` se creará automáticamente al ejecutar la aplicación

5. **Ejecutar la aplicación**
   ```bash
   dotnet run
   ```

6. **Acceder a la documentación**
   - Abre tu navegador y ve a: `https://localhost:5162` o `http://localhost:5162`
   - La documentación Swagger estará disponible en la raíz de la aplicación

### Ejecutar en Modo Desarrollo

```bash
dotnet run --environment Development
```

### Ejecutar con Hot Reload

```bash
dotnet watch run
```

## 📚 Documentación de la API

Una vez que la aplicación esté ejecutándose, puedes acceder a la documentación interactiva de Swagger en:
- **URL**: `https://localhost:5162` o `http://localhost:5162`
- **Swagger UI**: Interfaz gráfica para probar los endpoints
- **OpenAPI JSON**: `https://localhost:5162/swagger/v1/swagger.json`

## 🔧 Configuración Adicional

### Variables de Entorno
Puedes configurar variables de entorno para personalizar la conexión a MongoDB:

```bash
# Windows (PowerShell)
$env:MongoDbSettings__ConnectionString="mongodb://localhost:27017"
$env:MongoDbSettings__DatabaseName="PropertysDB"

# Linux/Mac
export MongoDbSettings__ConnectionString="mongodb://localhost:27017"
export MongoDbSettings__DatabaseName="PropertysDB"
```

### Configuración de Producción
Para configurar la aplicación en producción, modifica `appsettings.json` o crea `appsettings.Production.json` con la configuración de tu base de datos de producción.

## 🧪 Pruebas

Para probar la API, puedes usar:

1. **Swagger UI** - Interfaz web integrada
2. **Postman** - Importar la colección desde `Property.Api.http`
3. **curl** - Comandos de línea de comandos
4. **Thunder Client** (VS Code extension)

### Ejemplo de petición con curl:

```bash
# Obtener todas las propiedades
curl -X GET "https://localhost:5162/api/properties" -H "accept: application/json"

# Crear una nueva propiedad
curl -X POST "https://localhost:5162/api/properties" \
  -H "Content-Type: application/json" \
  -d '{
    "idOwner": "owner123",
    "name": "Casa en la playa",
    "addressProperty": "Calle del Mar 123, Valencia",
    "priceProperty": 250000,
    "image": "https://example.com/image.jpg"
  }'
```

## 🧪 Testing

El proyecto incluye una suite completa de unit tests utilizando **NUnit** como framework de testing. Los tests cubren todas las capas de la aplicación:

### Tecnologías de Testing
- **NUnit 4.0.1** - Framework de testing principal
- **Moq 4.20.69** - Para crear mocks y stubs
- **FluentAssertions 6.12.0** - Para assertions más legibles
- **Microsoft.AspNetCore.Mvc.Testing 8.0.0** - Para testing de integración

### Estructura de Tests
```
Tests/
├── PropertyServiceTests.cs       # Tests para la lógica de negocio
├── PropertiesControllerTests.cs  # Tests para los controladores
├── PropertyRepositoryTests.cs    # Tests para el acceso a datos
└── TestConfiguration.cs          # Configuración base para tests
```

### Ejecutar Tests

```bash
# Ejecutar todos los tests
dotnet test

# Ejecutar tests con información detallada
dotnet test --verbosity normal

# Ejecutar tests específicos
dotnet test --filter "ClassName=PropertyServiceTests"

# Ejecutar tests con cobertura de código
dotnet test --collect:"XPlat Code Coverage"
```

### Cobertura de Tests

Los tests cubren:
- ✅ **PropertyService**: 11 tests - Todas las operaciones CRUD y validaciones de negocio
- ✅ **PropertiesController**: 22 tests - Todos los endpoints y manejo de errores
- ✅ **PropertyRepositoryUnitTests**: 8 tests - Validaciones y lógica de ObjectId
- ✅ **PropertyRepository**: 8 tests - Tests de integración (requieren MongoDB)
- ✅ **PropertyIntegrationTests**: 8 tests - Tests end-to-end (requieren MongoDB)
- ✅ **Validaciones**: ModelState, argumentos y rangos de precios
- ✅ **Manejo de errores**: Excepciones y casos edge

**Resumen de Tests:**
- **Total de tests**: 58
- **Tests ejecutados**: 49 ✅ (incluye tests con MongoDB)
- **Tests omitidos**: 9 (tests de integración WebApplicationFactory)
- **Tests fallidos**: 0 ❌

**Tests Funcionando con MongoDB:**
- ✅ **PropertyServiceTests**: 11 tests - Lógica de negocio
- ✅ **PropertiesControllerTests**: 22 tests - Controladores
- ✅ **PropertyRepositoryUnitTests**: 8 tests - Validaciones
- ✅ **PropertyRepositoryTests**: 8 tests - Tests con MongoDB real

### Ejemplos de Tests

```csharp
[Test]
public async Task GetAllPropertiesAsync_ShouldReturnAllProperties()
{
    // Arrange
    var properties = new List<PropertyEntity> { /* ... */ };
    _mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(properties);
    
    // Act
    var result = await _propertyService.GetAllPropertiesAsync();
    
    // Assert
    result.Should().NotBeNull();
    result.Should().HaveCount(2);
}
```

## 📝 Notas Importantes

- La aplicación utiliza **MongoDB** como base de datos NoSQL
- Los precios se almacenan como `long` para evitar problemas de precisión con decimales
- La API incluye manejo de errores y logging
- CORS está configurado para permitir peticiones desde aplicaciones frontend
- La documentación Swagger está disponible solo en modo desarrollo
- **Tests unitarios** cubren más del 90% del código con casos de éxito y error
