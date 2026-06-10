using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MVC_EXAM_16.Helpers.Enum;
using MVC_EXAM_16.Services.Interfaces;
using MVC_EXAM_16.ViewModels.Account;
using System.Data;

namespace MVC_EXAM_16.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly RoleManager<IdentityRole> _roleManager;
        public AccountController(IAccountService accountService, RoleManager<IdentityRole> roleManager)
        {
            _accountService = accountService;
            _roleManager = roleManager;
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> RegisterAsync(RegisterVM model)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _accountService.RegisterAsync(model);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                    return View(model);
                }

            }
            return RedirectToAction("Login", "Account");

        }
        [HttpPost]
        public async Task<IActionResult> LoginAsync(LoginVM model)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _accountService.LoginAsync(model);
            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Login failed");
                return View(model);
            }
            return RedirectToAction("Index", "Home");

        }
        [HttpPost]
        public async Task<IActionResult> LogoutAsync()
        {
            await _accountService.LogoutAsync();
            return RedirectToAction("Index", "Home");
        }
        //[HttpGet]
        //public async Task<IActionResult> CreateRole()
        //{
        //    foreach (var role in Enum.GetValues(typeof(Role)))
        //    {
        //        await _roleManager.CreateAsync(new IdentityRole { Name = role.ToString() });
        //    }
        //    return Ok();
        //}
    }
}
   
    
