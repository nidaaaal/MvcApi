using MvcApi.Models.Common;
using MvcApi.Models.Entities;
using MvcApi.Models.ViewModels;

namespace MvcApi.Services.Interfaces
{
    public interface IUserService
    {
        Task<AccountResult> RegisterUser(RegisterViewModel userRegisterDto);

        Task<AccountResult> LoginUser(string username, string password);

        Task<UserProfileViewModel?> GetUserProfile(int id);

        Task<AccountResult> UpdateUserProfile(int id,UserProfileViewModel profileViewModel);

        Task<AccountResult> ChangePassword(int id,ChangePasswordViewModel changePasswordView);

        Task<AccountResult> UpdateImage(int id, IFormFile file);
    }
}
