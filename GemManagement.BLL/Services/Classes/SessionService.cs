using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.SessionViewModel;
using GymManagement.DAL.Models;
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
            var sessions = await _UnitOfWork.SessionRepository.GetSessionsWithTrainerAndCategory(ct);

            return sessions.Select(s => new SessionViewModel
            {
                Id = s.Id,
                Description = s.Description,
                Capacity = s.Capacity,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                TrainerName = s.Trainer?.Name ?? string.Empty,
                CategoryName = s.Category?.CategoryName ?? string.Empty,
                AvailableSlits = s.Capacity - (s.Members?.Count ?? 0)
            });

            if (sessions == null || !sessions.Any()) return null;

            var mappedSession = sessions.Select(S => new SessionViewModel ()

            {
                Id =S.Id,
                Description = S.Description,
                Capacity=S.Capacity,
                TrainerName=S.Trainer.Name,
                StartDate=S.StartDate,
                EndDate=S.EndDate,
            });

            foreach (var session in mappedSession)
            {
                session.AvailableSlots = session.Capacity - await _UnitOfWork.SessionRepository.CountOfBookedSlitsAsync(session.Id, ct);

                return mappedSession;
            }

        }
    }
} 
  