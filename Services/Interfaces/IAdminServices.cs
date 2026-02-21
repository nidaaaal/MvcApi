using MvcApi.Models.Common;
using MvcApi.Models.ViewModels;
using System.Reflection;

namespace MvcApi.Services.Interfaces
{
    public interface IAdminServices
    {
        Task<IEnumerable<UsersViewModel>> GetAllUsers();

        Task<UserProfileViewModel?> GetUserProfile(int id);

        Task<AccountResult> UpdateUserProfile(int id,UserProfileViewModel profileUpdateView);

        Task<ProfileImageViewModel?> GetProfileImage(int id);

        Task<AccountResult> UpdateImage(int id, IFormFile file);

        Task<AccountResult> DeleteUser(int id);

    }
}
