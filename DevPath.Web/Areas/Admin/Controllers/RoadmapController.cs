using DevPath.Models;
using DevPath.Services.Interfaces;
using DevPath.Web.Areas.Admin.Models;
using DevPath.Web.Filters;
using Microsoft.AspNetCore.Mvc;

namespace DevPath.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AdminAuthFilter] // <--- This locks the whole controller!
    public class RoadmapController : Controller
    {
        private readonly IRoadmapService _roadmapService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public RoadmapController(IRoadmapService roadmapService, IWebHostEnvironment webHostEnvironment)
        {
            _roadmapService = roadmapService;
            _webHostEnvironment = webHostEnvironment; // This helps us find the wwwroot path
        }

        // 1. List All Roadmaps
        public async Task<IActionResult> Index()
        {
            var roadmaps = await _roadmapService.GetAllRoadmapsAsync();
            return View(roadmaps);
        }

        // 2. Create Roadmap (GET)
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(RoadmapViewModel vm)
        {
            if (ModelState.IsValid)
            {
                string fileName = "default.jpg";

                if (vm.ImageFile != null)
                {
                    // 1. Define the folder path
                    string uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "images/roadmaps");

                    // 2. Create unique filename
                    fileName = Guid.NewGuid().ToString() + "-" + vm.ImageFile.FileName;

                    // 3. Save the file
                    string filePath = Path.Combine(uploadDir, fileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await vm.ImageFile.CopyToAsync(fileStream);
                    }
                }

                // 4. Map ViewModel back to the Database Entity
                var roadmap = new Roadmap
                {
                    Title = vm.Title,
                    ShortDescription = vm.ShortDescription,
                    LongDescription = vm.LongDescription,
                    ImageUrl = "/images/roadmaps/" + fileName
                };

                await _roadmapService.AddRoadmapAsync(roadmap);
                return RedirectToAction(nameof(Index));
            }
            return View(vm);
        }

        // 5. Edit Roadmap (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(RoadmapViewModel vm)
        {
            if (ModelState.IsValid)
            {
                // 1. Get the existing record from DB to ensure we have the current data
                var roadmap = await _roadmapService.GetRoadmapByIdAsync(vm.Id);
                if (roadmap == null) return NotFound();

                // 2. Handle Image Logic
                if (vm.ImageFile != null)
                {
                    // User uploaded a NEW image
                    string uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "images/roadmaps");
                    string fileName = Guid.NewGuid().ToString() + "-" + vm.ImageFile.FileName;
                    string filePath = Path.Combine(uploadDir, fileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await vm.ImageFile.CopyToAsync(fileStream);
                    }

                    // Update with new path
                    roadmap.ImageUrl = "/images/roadmaps/" + fileName;
                }
                // Else: If vm.ImageFile is null, we do nothing to roadmap.ImageUrl, 
                // effectively keeping the old one.

                // 3. Update other fields
                roadmap.Title = vm.Title;
                roadmap.ShortDescription = vm.ShortDescription;
                roadmap.LongDescription = vm.LongDescription;

                await _roadmapService.UpdateRoadmapAsync(roadmap);
                return RedirectToAction(nameof(Index));
            }
            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var roadmap = await _roadmapService.GetRoadmapByIdAsync(id);
            if (roadmap == null) return NotFound();

            // Map Entity -> ViewModel
            var vm = new RoadmapViewModel
            {
                Id = roadmap.Id,
                Title = roadmap.Title,
                ShortDescription = roadmap.ShortDescription,
                LongDescription = roadmap.LongDescription,
                ExistingImageUrl = roadmap.ImageUrl // This fills the hidden field!
            };

            return View(vm);
        }

        // 6. Delete Roadmap (POST - Safer than GET)
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _roadmapService.DeleteRoadmapAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}