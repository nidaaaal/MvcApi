using Microsoft.AspNetCore.Mvc;
using MvcApi.Models.ViewModels;
using MvcApi.Services.Interfaces;
using System.Reflection;

namespace MvcApi.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;

        public AccountController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }


        [HttpPost]

        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
               return View(model);
            }

            var result  = await _userService.RegisterUser(model);

            if (!result.IsSuccess)
            {
                ModelState.AddModelError("", result.ErrorMessage);
                return View(model);
            }

            TempData["SuccessMessage"] = "Registration successful. Please login.";
            return RedirectToAction("Login", "Account");

        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

           var result = await _userService.LoginUser(model.UserName,model.Password);

            if (!result.IsSuccess)
            {
                ModelState.AddModelError("", result.ErrorMessage);
                return View(model);
            }

            TempData["SuccessMessage"] ="Login Sucessfull";

            HttpContext.Session.SetInt32("userId", result.UserId??0);
            HttpContext.Session.SetString("token", result.Token ?? "");

            if (result.IsAdmin) return RedirectToAction("Users", "Admin");

            return RedirectToAction("Profile", "User");

        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {

            var result = await _userService.Logout();
            if (!result.IsSuccess)
            {
                ModelState.AddModelError("", result.ErrorMessage);
            }

            HttpContext.Session.Clear();


            TempData["SuccessMessage"] = "Logout Sucessfull";

            return RedirectToAction("Login");

        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            };

            var result = await _userService.ChangePassword(model);
            if (!result.IsSuccess)
            {
                ModelState.AddModelError("", result.ErrorMessage);
                return View(model);
            }

            TempData["SuccessMessage"] = "Password Changed Successfully";

            return RedirectToAction("Login");
        }

    }
}
