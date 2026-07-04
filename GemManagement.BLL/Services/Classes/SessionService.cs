using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.SessionViewModel;
using GymManagement.DAL.Repositories.Classes;
using GymManagement.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Services.Classes
{
    public class SessionService : IsessionService
    {
        private readonly IunitOfWork _UnitOfWork;
        private object _UnitOfWork1;

        public SessionService(IunitOfWork unitOfWork)
        {
            _UnitOfWork = unitOfWork;
        }

        public IunitOfWork Get_UnitOfWork1()
        {
            return _UnitOfWork;
        }


        public async Task<IEnumerable<SessionViewModel>> GetAllSessionAsync(CancellationToken ct = default)
        {
            var session = await _UnitOfWork1.SessionRepository.GetSessionsWithTrainerAndCategory(ct);
            return session.GetAllSessions();
        }
    }
} 
  