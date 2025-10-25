using Advertisements.Web.Models.Entities;
using Advertisements.Web.Models.Services.Dtos;
using AutoMapper;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Advertisements.Web.Models.Services.Mappers
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Advertisement, AdvertisementListDto>()
                .ForMember(dest => dest.LocationName, opt => opt.MapFrom(src => src.Location.Name));

            CreateMap<CreateAdvertisementDto, Advertisement>();

            CreateMap<Advertisement, AdvertisementDetailsDto>();

            CreateMap<PredictPriceInputDto, Advertisement>();
        }
    }
}
