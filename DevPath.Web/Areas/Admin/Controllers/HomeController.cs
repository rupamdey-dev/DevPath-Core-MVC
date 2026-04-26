using DevPath.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DevPath.Web.Areas.Admin.Controllers
{
        [Area("Admin")]
    public class HomeController : Controller
    {
        private readonly IRoadmapService _roadmapService;
        private readonly IContactService _contactService;

        public HomeController(IRoadmapService roadmapService, IContactService contactService)
        {
            _roadmapService = roadmapService;
            _contactService = contactService;
        }

        public async Task<IActionResult> Index()
        {
            var roadmaps = await _roadmapService.GetAllRoadmapsAsync();
            var messages = await _contactService.GetAllMessagesAsync();

            ViewBag.RoadmapCount = roadmaps.Count();
            ViewBag.MessageCount = messages.Count();

            return View();
        }

    }
}