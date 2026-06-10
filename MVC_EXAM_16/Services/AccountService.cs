using Microsoft.AspNetCore.Identity;
using MVC_EXAM_16.Helpers.Enum;
using MVC_EXAM_16.Models;
using MVC_EXAM_16.Services.Interfaces;
using MVC_EXAM_16.ViewModels.Account;
using System.Data;

namespace MVC_EXAM_16.Services
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        public AccountService(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }
        public async Task<SignInResult> LoginAsync(LoginVM model)
        {
            var user = await _userManager.FindByEmailAsync(model.EmailOrUsername) ??
                       await _userManager.FindByNameAsync(model.EmailOrUsername);
            if(user is null) return SignInResult.Failed;
            var result = await _signInManager.PasswordSignInAsync(user,model.Password,false, false);
            return result;
        }

        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }

        public async Task<IdentityResult> RegisterAsync(RegisterVM model)
        {
            var user = new AppUser
            {
                FullName = model.FullName,
                UserName = model.Username,
                Email = model.Email
            };
            var result = await _userManager.CreateAsync(user,model.Password);
            var role = await _userManager.AddToRoleAsync(user, nameof(Role.Member));
            return result;
        }
    }
}
