using AutoMapper;
using Azure;
using MvcApi.DTOs;
using MvcApi.Helper;
using MvcApi.Models.Common;
using MvcApi.Models.Entities;
using MvcApi.Models.ViewModels;
using MvcApi.Services.Interfaces;

namespace MvcApi.Services
{
    public class UserService : IUserService
    {
        private readonly IConfiguration _config;
        private readonly IApiClient _api;
        private readonly IMapper _mapper;
        private readonly ILogger<UserService> _logger;

        public UserService(IApiClient apiClient,IConfiguration configuration,IMapper mapper,ILogger<UserService> logger) 
        { 
            _api = apiClient;
            _config = configuration;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<AccountResult> RegisterUser(RegisterViewModel model)
        {
            _logger.LogInformation("Attempting to register a new user.");
            var requestDto = _mapper.Map<RegisterRequestDto>(model);

            var result = await _api.Post<RegisterRequestDto, ApiResponse<string>>("account/register", requestDto);
            if (result == null)
            {
                _logger.LogError("API returned a null response during user registration.");
                throw new Exception("API response was null.");
            }
            if (!result.IsSuccess)
            {
                _logger.LogWarning("User registration failed. API Message: {Message}", result.Message);
                return new AccountResult { IsSuccess = false, ErrorMessage = result.Message ?? "OPERATION FAILED" };
            }
            _logger.LogInformation("Successfully registered new user.");
            return new AccountResult { IsSuccess = true };
            
        }

        public async Task<AccountResult> LoginUser(string username, string password)
        {
            _logger.LogInformation("Attempting login for user: {Username}", username);

            var requestDto = new LoginRequestDto
            {
                UserName = username,
                Password = password
            };


            var result = await _api.Post<LoginRequestDto, ApiResponse<AuthResponseDto>>("account/login", requestDto);
            if (result == null)
            {
                _logger.LogError("API returned a null response during login for user: {Username}", username);
                throw new Exception("API response was null.");
            }


            if (!result.IsSuccess || result.Data == null)
            {
                _logger.LogWarning("Login failed for user: {Username}. API Message: {Message}", username, result.Message);
                return new AccountResult { IsSuccess = false, ErrorMessage = result.Message ?? "OPERATION FAILED" };
            }

            _logger.LogInformation("User: {Username} logged in successfully.", username);

            var token = result.Data?.Token;


            return new AccountResult { IsSuccess = true,UserId=result.Data?.Id ,Token = token ,IsAdmin = result.Data.IsAdmin };
        }

        public async Task<AccountResult> Logout()
        {
            _logger.LogInformation("Attempting to log out the current user.");

            var result = await _api.Post<ApiResponse<string>>("account/logout");
            if (result == null)
            {
                _logger.LogError("API returned a null response during user logout.");
                throw new Exception("API response was null.");
            }

            if (!result.IsSuccess)
            {
                _logger.LogWarning("Logout operation reported failure. API Message: {Message}", result.Message);

                return new AccountResult { IsSuccess = false, ErrorMessage = result.Message ?? "OPERATION FAILED" };
            }
            _logger.LogInformation("Successfully logged out user.");

            return new AccountResult { IsSuccess = true};
        }

        public async Task<UserProfileViewModel?> GetUserProfile()
        {
            _logger.LogInformation("Attempting to fetch current user's profile.");

            var result = await _api.Get<ApiResponse<Users?>>("user/profile");
            if (result == null)
            {
                _logger.LogError("API returned a null response during user logout.");
                throw new Exception("API response was null.");
            }

            var baseUrl = _config["API:ServerUrl"];

            if (!result.IsSuccess)
            {
                _logger.LogWarning("Failed to fetch current user's profile. API Message: {Message}", result.Message);

                return null;
            }
                    

            var profile = _mapper.Map<UserProfileViewModel>(result.Data);

            profile.ProfileImagePath = profile.ProfileImagePath == null ? $"{baseUrl}/images/profile.jpg" : $"{baseUrl}{profile.ProfileImagePath}";

            _logger.LogInformation("Successfully retrieved current user's profile.");

            return profile;

        }

        public async Task<AccountResult> UpdateUserProfile(UserProfileViewModel model)
        {
            _logger.LogInformation("Attempting to update current user's profile.");

            var requestDto = _mapper.Map<UpdateProfileDto>(model);

            var result = await _api.Put<UpdateProfileDto, ApiResponse<string>>("user/profile", requestDto);
            if (result == null)
            {
                _logger.LogError("API returned a null response when fetching current user's profile.");
                throw new Exception("API response was null.");
            }

            if (!result.IsSuccess)
            {
                _logger.LogWarning("Failed to update current user's profile. API Message: {Message}", result.Message);

                return new AccountResult { IsSuccess = false, ErrorMessage = result.Message ?? "OPERATION FAILED" };
            }

            _logger.LogInformation("Successfully updated current user's profile.");

            return new AccountResult { IsSuccess = true };
        }

        public async Task<AccountResult> ChangePassword(ChangePasswordViewModel model)
        {
            _logger.LogInformation("Attempting to change password for the current user.");


            var requestDto = new PasswordChangeDto
            {
                OldPassword = model.OldPassword,
                NewPassword = model.NewPassword,
                ConfirmPassword = model.ConfirmPassword
            };

            var result = await _api.Patch<PasswordChangeDto, ApiResponse<string>>($"account/password", requestDto);

            if (result == null)
            {
                _logger.LogError("API returned a null response when updating current user's profile.");
                throw new Exception("API response was null.");
            }

            if (!result.IsSuccess)
            {
                _logger.LogWarning("Password change failed. API Message: {Message}", result.Message);

                return new AccountResult { IsSuccess = false, ErrorMessage = result.Message ?? "OPERATION FAILED" };
            }

            _logger.LogInformation("Successfully changed password.");


            return new AccountResult { IsSuccess = true };

        }

        public async Task<AccountResult> UpdateImage(IFormFile file)
        {
            _logger.LogInformation("Attempting to update current user's profile image.");

            var result = await _api.PostFormFiles<ApiResponse<string>>("user/profile/image", file);
            if (result == null)
            {
                _logger.LogError("API returned a null response during password change.");
                throw new Exception("API response was null.");
            }

            if (!result.IsSuccess)
            {
                _logger.LogWarning("Failed to update profile image. API Message: {Message}", result.Message);

                return new AccountResult { IsSuccess = false, ErrorMessage = result.Message ?? "OPERATION FAILED" };
            }

            _logger.LogInformation("Successfully updated current user's profile image.");
            return new AccountResult { IsSuccess = true };
         
        }

    }
}
