using DevPath.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using DevPath.Models;

namespace DevPath.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IRoadmapService _roadmapService;
        private readonly IContactService _contactService; // 1. Declare the field

        // 2. Add IContactService to the constructor parameters
        public HomeController(IRoadmapService roadmapService, IContactService contactService)
        {
            _roadmapService = roadmapService;
            _contactService = contactService; // 3. Assign it
        }

        public async Task<IActionResult> Index()
        {
            var allRoadmaps = await _roadmapService.GetAllRoadmapsAsync();
            var featured = allRoadmaps.Take(3);
            return View(featured);
        }

        // 4. Don't forget the GET version of Contact, otherwise the form won't load!
        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(ContactMessage model)
        {
            // 1. Remove the date from the 'Validation' check since it's not in the form
            ModelState.Remove("SubmittedAt");

            if (ModelState.IsValid)
            {
                // 2. Send to Service
                await _contactService.SaveMessageAsync(model);

                // 3. Set Success Message
                TempData["Success"] = "We received your message!";
                return RedirectToAction("Contact");
            }

            // 4. If invalid, return the view with error messages
            return View(model);
        }
    }
}