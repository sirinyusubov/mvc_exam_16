using Microsoft.AspNetCore.Identity;
using MVC_EXAM_16.ViewModels.Account;

namespace MVC_EXAM_16.Services.Interfaces
{
    public interface IAccountService
    {
        Task<IdentityResult> RegisterAsync(RegisterVM model);
        Task<SignInResult> LoginAsync(LoginVM model);
        Task LogoutAsync();
    }
}
