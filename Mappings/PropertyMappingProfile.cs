using AutoMapper;
using Property.Api.DTOs;
using Property.Api.Models;

namespace Property.Api.Mappings;

public class PropertyMappingProfile : Profile
{
    public PropertyMappingProfile()
    {
        // PropertyEntity <-> PropertyDto (bidireccional)
        CreateMap<PropertyEntity, PropertyDTO>().ReverseMap();
        
        // CreatePropertyDto -> PropertyEntity (solo una dirección)
        CreateMap<CreatePropertyDTO, PropertyEntity>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());
    }
}