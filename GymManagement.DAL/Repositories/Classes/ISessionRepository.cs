using GymManagement.DAL.Models;

using GymManagement.DAL.Repositories.Interfaces;
    public interface ISessionRepository
    {
    Task<int> CountOfBookedSlitsAsync(int id, CancellationToken ct);
    public Task<IEnumerable<Session>> GetSessionsWithTrainerAndCategory(CancellationToken ct = default);
        
    }
