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

        public UserService(IApiClient apiClient,IConfiguration configuration,IMapper mapper) 
        { 
            _api = apiClient;
            _config = configuration;
            _mapper = mapper;
        }

        public async Task<AccountResult> RegisterUser(RegisterViewModel model)
        {
            var requestDto = _mapper.Map<RegisterRequestDto>(model);

                var result = await _api.Post<RegisterRequestDto, ApiResponse<string>>("account/register", requestDto) ?? throw new Exception();
                if (!result.IsSuccess)
                {
                    return new AccountResult { IsSuccess = false, ErrorMessage = result.Message ?? "OPERATION FAILED" };
                }
                return new AccountResult { IsSuccess = true };
            
        }

        public async Task<AccountResult> LoginUser(string username, string password)
        {
            var requestDto = new LoginRequestDto
            {
                UserName = username,
                Password = password
            };

            
                var result = await _api.Post<LoginRequestDto, ApiResponse<AuthResponseDto>>("account/login", requestDto) ?? throw new Exception();

                var token = result.Data?.Token;
                if (!result.IsSuccess)
                {
                    return new AccountResult { IsSuccess = false, ErrorMessage = result.Message ?? "OPERATION FAILED" };
                }

                return new AccountResult { IsSuccess = true,UserId=result.Data?.Id ,Token = token ,IsAdmin = result.Data.IsAdmin };
        }

        public async Task<AccountResult> Logout()
        {
            var result = await _api.Post<ApiResponse<string>>("account/logout") ?? throw new Exception();

            if (!result.IsSuccess)
            {
                return new AccountResult { IsSuccess = false, ErrorMessage = result.Message ?? "OPERATION FAILED" };
            }
            return new AccountResult { IsSuccess = true};
        }

        public async Task<UserProfileViewModel?> GetUserProfile()
        {

            var result = await _api.Get<ApiResponse<Users?>>("user/profile") ?? throw new Exception();

            var baseUrl = _config["API:ServerUrl"];

            if (!result.IsSuccess) return null;

            var profile = _mapper.Map<UserProfileViewModel>(result.Data);

            profile.ProfileImagePath = profile.ProfileImagePath == null ? $"{baseUrl}/images/profile.jpg" : $"{baseUrl}{profile.ProfileImagePath}";

            return profile;

        }

        public async Task<AccountResult> UpdateUserProfile(UserProfileViewModel model)
        {
            var requestDto = _mapper.Map<UpdateProfileDto>(model);

            var result = await _api.Put<UpdateProfileDto, ApiResponse<string>>("user/profile", requestDto) ?? throw new Exception();

                if (!result.IsSuccess)
                {
                    return new AccountResult { IsSuccess = false, ErrorMessage = result.Message ?? "OPERATION FAILED" };
                }
                return new AccountResult { IsSuccess = true };
        }

        public async Task<AccountResult> ChangePassword(ChangePasswordViewModel model)
        {
            var requestDto = new PasswordChangeDto
            {
                OldPassword = model.OldPassword,
                NewPassword = model.NewPassword,
                ConfirmPassword = model.ConfirmPassword
            };

            var result = await _api.Patch<PasswordChangeDto, ApiResponse<string>>($"account/password", requestDto) ?? throw new Exception();

            if (!result.IsSuccess)
            {
                return new AccountResult { IsSuccess = false, ErrorMessage = result.Message ?? "OPERATION FAILED" };
            }
            return new AccountResult { IsSuccess = true };

        }

        public async Task<AccountResult> UpdateImage(IFormFile file)
        {

               var result = await _api.PostFormFiles<ApiResponse<string>>("user/profile/image", file) ?? throw new Exception();

                if (!result.IsSuccess)
                {
                    return new AccountResult { IsSuccess = false, ErrorMessage = result.Message ?? "OPERATION FAILED" };
                }
                return new AccountResult { IsSuccess = true };
         
        }

    }
}
