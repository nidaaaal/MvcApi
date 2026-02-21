using AutoMapper;
using MvcApi.DTOs;
using MvcApi.Helper;
using MvcApi.Models.Common;
using MvcApi.Models.Entities;
using MvcApi.Models.ViewModels;
using MvcApi.Services.Interfaces;
using System.Reflection;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MvcApp.Services
{
    public class AdminServices : IAdminServices
    {
        private readonly IApiClient _api;
        private readonly IConfiguration _config;
        private readonly IMapper _mapper;

        public AdminServices(IApiClient api,IConfiguration configuration,IMapper mapper)
        {
            _api = api;
            _config = configuration;
            _mapper = mapper;
          
        }

        public async Task<IEnumerable<UsersViewModel>> GetAllUsers()
        {
            var response = await _api.Get<ApiResponse<IEnumerable<UsersViewDto>>>("admin/users") ?? throw new Exception();

            if (!response.IsSuccess) throw new Exception();

            var users = _mapper.Map<List<UsersViewModel>>(response.Data);

            return users;
           
        }

        public async Task<UserProfileViewModel?> GetUserProfile(int id)
        {
            var response = await _api.Get<ApiResponse<Users>>($"admin/user/{id}") ?? throw new Exception();

            if (!response.IsSuccess) return null;


            var baseUrl = _config["API:ServerUrl"];

            var profile = _mapper.Map<UserProfileViewModel>(response.Data);

            profile.ProfileImagePath = profile.ProfileImagePath == null ? $"{baseUrl}/images/profile.jpg" : $"{baseUrl}{profile.ProfileImagePath}";

            return profile;

        }

        public async Task<AccountResult> UpdateUserProfile(int id, UserProfileViewModel model)
        {
            var requestDto = _mapper.Map<UpdateProfileDto>(model);
            
            var result = await _api.Put<UpdateProfileDto, ApiResponse<string>>($"admin/user/{id}", requestDto) ?? throw new Exception();

            if (!result.IsSuccess)
            {
                return new AccountResult { IsSuccess = false, ErrorMessage = result.Message ?? "OPERATION FAILED" };
            }
            return new AccountResult { IsSuccess = true };
        }

        public async Task<ProfileImageViewModel?> GetProfileImage(int id)
        {
            var response = await _api.Get<ApiResponse<ProfileImageDto>>($"user/{id}/image") ?? throw new Exception();

            if (!response.IsSuccess) return null;

            var profileImage = _mapper.Map<ProfileImageViewModel>(response.Data);

            return profileImage;

        }

        public async Task<AccountResult> UpdateImage(int id, IFormFile file)
        {
            var result = await _api.PostFormFiles<ApiResponse<string>>($"admin/usrer/{id}/image", file) ?? throw new Exception();

            if (!result.IsSuccess)
            {
                return new AccountResult { IsSuccess = false, ErrorMessage = result.Message ?? "OPERATION FAILED" };
            }
            return new AccountResult { IsSuccess = true };

        }

        public async Task<AccountResult> DeleteUser(int id)
        {
            var response = await _api.Delete<ApiResponse<string>>($"admin/user/{id}") ?? throw new Exception();

            if (!response.IsSuccess) return new AccountResult { IsSuccess = false, ErrorMessage = response.Message ?? "operation failed" };

            return new AccountResult { IsSuccess = true };
        }

    }
}
