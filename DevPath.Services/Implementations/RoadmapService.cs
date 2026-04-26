using DevPath.Data;
using DevPath.Models;
using DevPath.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DevPath.Services.Implementations
{
    public class RoadmapService : IRoadmapService
    {
        private readonly ApplicationDbContext _context;

        public RoadmapService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Roadmap>> GetAllRoadmapsAsync()
            => await _context.Roadmaps.ToListAsync();

        public async Task<Roadmap?> GetRoadmapByIdAsync(int id)
            => await _context.Roadmaps.FindAsync(id);

        public async Task AddRoadmapAsync(Roadmap roadmap)
        {
            await _context.Roadmaps.AddAsync(roadmap);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateRoadmapAsync(Roadmap roadmap)
        {
            _context.Roadmaps.Update(roadmap);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteRoadmapAsync(int id)
        {
            var roadmap = await _context.Roadmaps.FindAsync(id);
            if (roadmap != null)
            {
                _context.Roadmaps.Remove(roadmap);
                await _context.SaveChangesAsync();
            }
        }
    }
}