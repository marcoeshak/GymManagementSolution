using GymManagement.DAL.Models;
using GymManagement.DAL.Repositories.Interfaces;
using GymManagement.DbContexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.DAL.Repositories.Classes
{
    public class UnitOfWork : IunitOfWork
    {
        private readonly GymDbContext _dbContext;
        private readonly Dictionary<String, Object> _repositoryies = [];

        public UnitOfWork(GymDbContext dbContext, ISessionRepository sessionRepository)

        {
            _dbContext = dbContext;
            SessionRepository = sessionRepository;
        }



        public ISessionRepository SessionRepository { get; }

        public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new()
        {
            throw new NotImplementedException();
        }

        public Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}
