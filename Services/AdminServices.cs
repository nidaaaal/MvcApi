using AutoMapper;
using Microsoft.Extensions.Logging;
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
        private readonly ILogger<AdminServices> _logger;

        public AdminServices(IApiClient api,IConfiguration configuration,IMapper mapper,ILogger<AdminServices> logger)
        {
            _api = api;
            _config = configuration;
            _mapper = mapper;
            _logger = logger;
          
        }

        public async Task<IEnumerable<UsersViewModel>> GetAllUsers()
        {
            _logger.LogInformation("Attempting to fetch all users.");

            var response = await _api.Get<ApiResponse<IEnumerable<UsersViewDto>>>("admin/users");
           if (response == null)
            {
                _logger.LogError("API returned a null response when fetching all users.");

                throw new Exception("Api Response Null");
            }


            if (!response.IsSuccess)
            {
                _logger.LogWarning("Failed to fetch users. API responded with: {Message}", response.Message);
                throw new Exception(response.Message ?? "Operation failed");
            }

            var users = _mapper.Map<List<UsersViewModel>>(response.Data);
            _logger.LogInformation("Successfully retrieved {UserCount} users.", users.Count);
            return users;
           
        }

        public async Task<UserProfileViewModel?> GetUserProfile(int id)
        {
            var response = await _api.Get<ApiResponse<Users>>($"admin/user/{id}");
            if (response == null)
            {
                _logger.LogError("API returned a null response when fetching profile for User ID: {UserId}", id);
                throw new Exception("API response was null.");
            }

            if (!response.IsSuccess)
            {
                _logger.LogWarning("Failed to fetch profile for User ID: {UserId}. API Message: {Message}", id, response.Message);
                return null;
            }


            var baseUrl = _config["API:ServerUrl"];

            var profile = _mapper.Map<UserProfileViewModel>(response.Data);

            profile.ProfileImagePath = profile.ProfileImagePath == null ? $"{baseUrl}/images/profile.jpg" : $"{baseUrl}{profile.ProfileImagePath}";
           
            _logger.LogInformation("Successfully retrieved user profile for ID: {UserId}", id);
           
            return profile;

        }

        public async Task<AccountResult> UpdateUserProfile(int id, UserProfileViewModel model)
        {
            _logger.LogInformation("Attempting to update user profile for ID: {UserId}", id);

            var requestDto = _mapper.Map<UpdateProfileDto>(model);

            var result = await _api.Put<UpdateProfileDto, ApiResponse<string>>($"admin/user/{id}", requestDto);
           if(result == null)
            {
                _logger.LogError("API returned a null response when updating profile for User ID: {UserId}", id);
                throw new Exception("API response was null.");
            }

            if (!result.IsSuccess)
            {
                _logger.LogWarning("Failed to update profile for User ID: {UserId}. API Message: {Message}", id, result.Message);
                return new AccountResult { IsSuccess = false, ErrorMessage = result.Message ?? "OPERATION FAILED" };
            }
            _logger.LogInformation("Successfully updated user profile for ID: {UserId}", id);
            return new AccountResult { IsSuccess = true };
        }

        public async Task<ProfileImageViewModel?> GetProfileImage(int id)
        {
            var baseUrl = _config["API:ServerUrl"];

            _logger.LogInformation("Attempting to fetch profile image for User ID: {UserId}", id);

            var response = await _api.Get<ApiResponse<ProfileImageDto>>($"admin/user/{id}/image");

            if(response == null)
            {
                _logger.LogError("API returned a null response when fetching profile image for User ID: {UserId}", id);
                throw new Exception("API response was null.");

            }

            if (!response.IsSuccess)
            {
                _logger.LogWarning("Failed to fetch profile image for User ID: {UserId}. API Message: {Message}", id, response.Message);
                return null;
            }

            var profileImage = _mapper.Map<ProfileImageViewModel>(response.Data);

            profileImage.ExistingImagePath = profileImage.ExistingImagePath == null ? $"{baseUrl}/images/profile.jpg" : $"{baseUrl}{profileImage.ExistingImagePath}";



            _logger.LogInformation("Successfully retrieved profile image for User ID: {UserId}", id);
            return profileImage;

        }

        public async Task<AccountResult> UpdateImage(int id, IFormFile file)
        {
            _logger.LogInformation("Attempting to update profile image for User ID: {UserId}", id);

            var result = await _api.PostFormFiles<ApiResponse<string>>($"admin/user/{id}/image", file);
            if (result == null)
            {
                _logger.LogError("API returned a null response when updating profile image for User ID: {UserId}", id);
                throw new Exception("API response was null.");
            }

            if (!result.IsSuccess)
            {
                _logger.LogWarning("Failed to update profile image for User ID: {UserId}. API Message: {Message}", id, result.Message);

                return new AccountResult { IsSuccess = false, ErrorMessage = result.Message ?? "OPERATION FAILED" };
            }
            _logger.LogInformation("Successfully updated profile image for User ID: {UserId}", id);
            return new AccountResult { IsSuccess = true };

        }

        public async Task<AccountResult> DeleteUser(int id)
        {
            _logger.LogInformation("Attempting to delete User ID: {UserId}", id);

            var response = await _api.Delete<ApiResponse<string>>($"admin/user/{id}");

            if (response == null)
            {
                _logger.LogError("API returned a null response when deleting User ID: {UserId}", id);
                throw new Exception("API response was null.");
            }


            if (!response.IsSuccess)
            {
                _logger.LogWarning("Failed to delete User ID: {UserId}. API Message: {Message}", id, response.Message);
                return new AccountResult { IsSuccess = false, ErrorMessage = response.Message ?? "operation failed" };
            }
            _logger.LogInformation("Successfully deleted User ID: {UserId}", id);
            return new AccountResult { IsSuccess = true };
        }

    }
}
