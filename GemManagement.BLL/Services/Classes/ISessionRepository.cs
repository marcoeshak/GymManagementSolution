using GymManagement.DAL.Models;
using GymManagement.DAL.Repositories.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Services.Classes
{
    public class ISessionRepository : IGenericRepository<Session>
    {
        public Task<int> AddAsync(Session entity, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<bool> AnyAsync(Expression<Func<Session, bool>> predicate, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<int> DeleteAsync(Session entity, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<Session?> FirstOrDefaultAsync(Expression<Func<Session, bool>> predicate, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Session>> GetAllAsync(bool tracking = false, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<Session?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<int> UpdateAsync(Session entity, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
        public  Task<IEnumerable<Session>> GetSessionsWithTrainerAndCategory(CancellationToken ct = default)
        {
            return GetSessionsWithTrainerAndCategory(ct);
        }



    }
}
