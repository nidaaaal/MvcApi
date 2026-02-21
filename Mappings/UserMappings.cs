using AutoMapper;
using MvcApi.DTOs;
using MvcApi.Models.ViewModels;

namespace MvcApi.Mappings
{
    public class UserMappings : Profile
    {
        public UserMappings()
        {
            CreateMap<RegisterViewModel, RegisterRequestDto>()
                .ForMember(des => des.DateOfBirth, opt => opt.MapFrom(src =>
                new DateTime(src.Year, src.Month, src.Day)))
                .ForMember(dest => dest.Gender,
                opt => opt.MapFrom(src => src.Gender == 1))
                .ForMember(des => des.ZipCode, opt => opt.MapFrom(src =>
                int.Parse(src.ZipCode)));
        }
    }
}
