using DevPath.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DevPath.Web.Controllers
{
    public class RoadmapController : Controller
    {
        private readonly IRoadmapService _roadmapService;

        public RoadmapController(IRoadmapService roadmapService)
        {
            _roadmapService = roadmapService;
        }

        // 1. List all roadmaps for the public
        public async Task<IActionResult> Index()
        {
            // This fetches every roadmap you've created in the Admin panel
            var allRoadmaps = await _roadmapService.GetAllRoadmapsAsync();
            return View(allRoadmaps);
        }

        // 2. The deep-dive page for a specific role
        public async Task<IActionResult> Details(int id)
        {
            var roadmap = await _roadmapService.GetRoadmapByIdAsync(id);
            if (roadmap == null) return NotFound();

            return View(roadmap);
        }
    }
}