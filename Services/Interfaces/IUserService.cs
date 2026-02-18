using MvcApi.Models.Common;
using MvcApi.Models.Entities;
using MvcApi.Models.ViewModels;

namespace MvcApi.Services.Interfaces
{
    public interface IUserService
    {
        Task<AccountResult> RegisterUser(RegisterViewModel userRegisterDto);

        Task<AccountResult> LoginUser(string username, string password);
        Task<AccountResult> Logout();

        Task<UserProfileViewModel?> GetUserProfile();

        Task<AccountResult> UpdateUserProfile(UserProfileViewModel profileViewModel);

        Task<AccountResult> ChangePassword(ChangePasswordViewModel changePasswordView);

        Task<AccountResult> UpdateImage(IFormFile file);
    }
}
