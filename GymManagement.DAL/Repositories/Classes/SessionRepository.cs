using GymManagement.DAL.Models;
using GymManagement.DbContexts;
using Microsoft.EntityFrameworkCore;
using GymManagement.DAL.Repositories.Interfaces;

namespace GymManagement.DAL.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly GymDbContext _dbContext;

        public SessionRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> CountOfBookedSlitsAsync(int sessionId , CancellationToken ct = default)
        {
            return await _dbContext.Booking.AsNoTracking().CountAsync(B=>B.SessionId==sessionId);  
        }

        public async Task<IEnumerable<Session>> GetSessionsWithTrainerAndCategory(CancellationToken ct = default)
        {
            var query = _dbContext.Sessions
                .AsNoTracking()
                .Include(s => s.Trainer)
                .Include(s => s.Category);

            return await query.ToListAsync(ct);
        }
    }
}
