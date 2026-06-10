using Microsoft.AspNetCore.Mvc;
using MVC_EXAM_16.Services.Interfaces;


namespace MVC_EXAM_16.Controllers
{
    public class HomeController : Controller
    {
        private readonly ITeamService _teamService;
        public HomeController(ITeamService teamService)
        {
            _teamService = teamService;
        }
        public async Task<IActionResult> Index()
        {
            var teams = await _teamService.GetAllAsync();

            return View(teams);
        }

    }
}
