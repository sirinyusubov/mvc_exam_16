using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVC_EXAM_16.Models;
using MVC_EXAM_16.Services.Interfaces;

namespace MVC_EXAM_16.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class TeamController : Controller
    {
        private readonly ITeamService _teamService;
        public TeamController(ITeamService teamService)
        {
            _teamService = teamService;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var teams = await _teamService.GetAllAsync();
            return View(teams);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Team model)
        {
            if(!ModelState.IsValid) return View(model);
            await _teamService.CreateAsync(model);
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return BadRequest();
            await _teamService.DeleteAsync(id.Value);
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Detail(int? id)
        {
            if (id is null) return BadRequest();
            var team = await _teamService.GetByIdAsync(id.Value);
            return View(team);
        }
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            
            var team = await _teamService.GetByIdAsync(id);
            if(team == null) return NotFound();
            return View(team);
        }
        [HttpPost]
        public async Task<IActionResult> Update(Team model)
        {
            if(!ModelState.IsValid) return View(model);
            await _teamService.UpdateAsync(model);
            return RedirectToAction(nameof(Index));
        }

    }
}
