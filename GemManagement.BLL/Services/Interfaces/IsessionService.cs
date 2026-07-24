using GymManagement.BLL.Services.Classes;
using GymManagement.BLL.ViewModels.SessionViewModel;
using GymManagement.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Services.Interfaces
{
    public interface IsessionService
    {
        // Get All Session

        public Task<IEnumerable<SessionViewModel>> GetAllSessionAsync(CancellationToken ct = default);

    }
}
