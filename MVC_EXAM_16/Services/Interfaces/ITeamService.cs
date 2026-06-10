using MVC_EXAM_16.Models;

namespace MVC_EXAM_16.Services.Interfaces
{
    public interface ITeamService
    {
        Task<IEnumerable<Team>> GetAllAsync();
        Task CreateAsync(Team team);
        Task<Team> GetByIdAsync(int id);
        Task DeleteAsync(int id);
        Task UpdateAsync(Team team);
    }
}
