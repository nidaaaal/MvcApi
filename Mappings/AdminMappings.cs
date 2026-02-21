using AutoMapper;
using MvcApi.DTOs;
using MvcApi.Models.Entities;
using MvcApi.Models.ViewModels;
namespace MvcApi.Mappings
{
    public class AdminMappings : Profile
    {
        public AdminMappings()
        {
            CreateMap<UsersViewDto, UsersViewModel>();

            CreateMap<UserProfileViewModel, UpdateProfileDto>()
            .ForMember(dest => dest.DateOfBirth,
                opt => opt.MapFrom(src =>
                    new DateTime(src.Year, src.Month, src.Day)))
            .ForMember(dest => dest.Gender,
                opt => opt.MapFrom(src => src.GenderCode == 1 ));

            CreateMap<Users, UserProfileViewModel>()
            .ForMember(dest => dest.DateOfBirth,
                opt => opt.MapFrom(src => src.DateOfBirth.ToString("dd/MM/yyyy")))
            .ForMember(dest => dest.Day,
                opt => opt.MapFrom(src => src.DateOfBirth.Day))
            .ForMember(dest => dest.Month,
                opt => opt.MapFrom(src => src.DateOfBirth.Month))
            .ForMember(dest => dest.Year,
                opt => opt.MapFrom(src => src.DateOfBirth.Year))
            .ForMember(dest => dest.Gender,
                opt => opt.MapFrom(src => src.Gender ? "Male" : "Female"));

            CreateMap<ProfileImageDto,ProfileImageViewModel>();

        }



    }
}
