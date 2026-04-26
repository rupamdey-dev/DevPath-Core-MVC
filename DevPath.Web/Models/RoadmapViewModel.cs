using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace DevPath.Web.Areas.Admin.Models
{
    public class RoadmapViewModel
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; } = string.Empty;
        public string? ShortDescription { get; set; }
        public string? LongDescription { get; set; }

        // This is for the actual file upload
        public IFormFile? ImageFile { get; set; }

        // This stores the path for the database
        public string? ExistingImageUrl { get; set; }
    }
}