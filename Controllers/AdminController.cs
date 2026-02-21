using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MvcApi.Models.ViewModels;
using MvcApi.Services.Interfaces;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Reflection;

namespace MvcApp.Controllers
{
    public class AdminController : Controller
    {
        private readonly IAdminServices _adminServices;


        public AdminController(IAdminServices adminServices)
        {
            _adminServices = adminServices;
        }

        [HttpGet]
        public async Task<IActionResult> Users()
        {
            var users = await _adminServices.GetAllUsers();

            return View(users);
        }

        [HttpGet]
        public async Task<IActionResult> EditUser(int id)
        {
            var user = await _adminServices.GetUserProfile(id);

            if (user == null)
            {
                ModelState.AddModelError("", "No User Found On The curresponding id ");
            }

            Response.HttpContext.Session.Remove("userId");

            Response.HttpContext.Session.SetInt32("userId", id);

            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> EditUser(int id,UserProfileViewModel model)
        {

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _adminServices.UpdateUserProfile(id, model);

            if (!result.IsSuccess)
            {
                ModelState.AddModelError("", result.ErrorMessage);
                return View(model);
            }

            TempData["SuccessMessage"] = "Profile Updated successfully.";

            return RedirectToAction("EditUser", new {id});

        }

        [HttpGet]

        public async Task<IActionResult> EditImage(int id)
        {
            var model = await _adminServices.GetProfileImage(id);

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EditImage(int id,ProfileImageViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _adminServices.UpdateImage(id, model.File);

            if (!result.IsSuccess)
            {
                ModelState.AddModelError("", result.ErrorMessage);
                return View(model);
            }

            TempData["SuccessMessage"] = "Image updated successfully";

            return RedirectToAction("EditUser","Admin" ,new { id });
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var result = await _adminServices.DeleteUser(id);

            if (!result.IsSuccess)
            {
                ModelState.AddModelError("", result.ErrorMessage);
                return RedirectToAction("Users");
            }


            TempData["SuccessMessage"] = "User Deleted successfully";

            return RedirectToAction("Users", "Admin");


        }

    }
}
