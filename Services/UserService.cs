using MvcApi.Helper;
using MvcApi.Services.Interfaces;
using MvcApi.Models.Common;
using MvcApi.Models.Entities;
using MvcApi.Models.ViewModels;
using MvcApi.DTOs;

namespace MvcApi.Services
{
    public class UserService : IUserService
    {
        private readonly IConfiguration _config;
        private readonly IApiClient _api;

        public UserService(IApiClient apiClient,IConfiguration configuration) 
        { 
            _api = apiClient;
            _config = configuration;
        }

        public async Task<AccountResult> RegisterUser(RegisterViewModel model)
        {
            var dob = new DateTime(model.Year, model.Month, model.Day);
            var requestDto = new RegisterRequestDto
            {
                UserName = model.UserName,
                Password = model.Password,
                FirstName = model.FirstName,
                LastName = model.LastName,
                DisplayName = model.DisplayName,
                DateOfBirth = dob,
                Gender = model.Gender == 1 ? true:false,
                Address = model.Address,
                State = model.State,
                City = model.City,
                ZipCode = int.Parse(model.ZipCode),
                Mobile = model.Mobile,
                Phone = model.Phone
            };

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
                if (!result.IsSuccess && token==null)
                {
                    return new AccountResult { IsSuccess = false, ErrorMessage = result.Message ?? "OPERATION FAILED" };
                }

                return new AccountResult { IsSuccess = true,UserId=result.Data?.Id ,Token = token };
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

            var profile = result.Data ?? throw new Exception();

            return new UserProfileViewModel
            {
                FirstName = profile.FirstName,
                LastName = profile.LastName,
                DisplayName = profile.DisplayName ?? "",
                DateOfBirth = profile.DateOfBirth.ToString("dd/MM/yyyy"),
                Day = profile.DateOfBirth.Day,
                Month = profile.DateOfBirth.Month,
                Year = profile.DateOfBirth.Year,
                Age = profile.Age,
                Gender = profile.Gender ? "Male" : "Female",
                Address = profile.Address ?? "",
                City = profile.City ?? "",
                State = profile.State ?? "",
                ZipCode = profile.ZipCode,
                Phone = profile.Phone,
                Mobile = profile.Mobile ?? "",
                ProfilePath = profile.ProfileImagePath == null ? $"{baseUrl}/images/profile.jpg" : $"{baseUrl}{profile.ProfileImagePath}"
            };
            
        }

        public async Task<AccountResult> UpdateUserProfile(UserProfileViewModel model)
        {
            var dob = new DateTime(model.Year, model.Month, model.Day);

            var requestDto = new UpdateProfileDto
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                DisplayName = model.DisplayName,
                DateOfBirth = dob,
                Gender = model.GenderCode == 1 ? true : false,
                Address = model.Address,
                City = model.City,
                State = model.State,
                ZipCode = model.ZipCode,
                Phone = model.Phone,
                Mobile = model.Mobile
            };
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
