using DevPath.Models;

namespace DevPath.Services.Interfaces
{
    public interface IRoadmapService
    {
        Task<IEnumerable<Roadmap>> GetAllRoadmapsAsync();
        Task<Roadmap?> GetRoadmapByIdAsync(int id);
        Task AddRoadmapAsync(Roadmap roadmap);
        Task UpdateRoadmapAsync(Roadmap roadmap);
        Task DeleteRoadmapAsync(int id);
    }
}