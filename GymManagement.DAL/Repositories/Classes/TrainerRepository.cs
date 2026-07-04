using GymManagement.DAL.Models;
using GymManagement.DAL.Repositories.Interfaces;
using GymManagement.DbContexts;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagement.DAL.Repositories.Classes
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDbContext _context;

        public TrainerRepository(GymDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Trainer>> GetAllAsync(bool tracking = false, CancellationToken ct = default)
            => tracking
                ? await _context.Trainers.ToListAsync(ct)
                : await _context.Trainers.AsNoTracking().ToListAsync(ct);

        public Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default)
            => _context.Trainers.FirstOrDefaultAsync(t => t.Id == id, ct);

        public async Task<int> AddAsync(Trainer trainer, CancellationToken ct = default)
        {
            await _context.Trainers.AddAsync(trainer, ct);
            return await _context.SaveChangesAsync(ct);
        }

        public async Task<int> UpdateAsync(Trainer trainer, CancellationToken ct = default)
        {
            _context.Trainers.Update(trainer);
            return await _context.SaveChangesAsync(ct);
        }

        public async Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default)
        {
            _context.Trainers.Remove(trainer);
            return await _context.SaveChangesAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default)
            => await _context.Trainers.AnyAsync(predicate, ct);
    }
}
