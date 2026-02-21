using Microsoft.AspNetCore.Mvc;
using MvcApi.Models.ViewModels;
using MvcApi.Services.Interfaces;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using static System.Net.Mime.MediaTypeNames;

namespace MvcApi.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }


        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var result = await _userService.GetUserProfile();


            if(result == null)
            {
                ModelState.AddModelError("", "Please Login Again !");
                return RedirectToAction("Login", "Account");

            }

            HttpContext.Session.SetString("name", result.DisplayName ?? result.FirstName);

            HttpContext.Session.SetString("profileImage",result.ProfileImagePath);
            
            return View(result);
        }

        [HttpPost]
        public async Task<IActionResult> Profile(UserProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }


            var result = await _userService.UpdateUserProfile(model);

            if (!result.IsSuccess)
            {
                ModelState.AddModelError("",result.ErrorMessage);
                return View(model);
            }

            TempData["SuccessMessage"] = "Profile Updated successfully.";

            return RedirectToAction("Profile");
            
        }

        [HttpGet]
        public IActionResult ProfileImage()
        {
            return View(new ProfileImageViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> ProfileImage(ProfileImageViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var result = await _userService.UpdateImage(model.File);

            if (!result.IsSuccess)
            {
                ModelState.AddModelError("", result.ErrorMessage);
                return View(model);
            }

            TempData["SuccessMessage"] = "Image updated successfully";

            return RedirectToAction("Profile");
        }


    }
}
