using GymManagement.BLL.Services.Classes;
using GymManagement.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers
{
    public class SessionController : Controller
    {
        private readonly IsessionService sessionservice;
        private object _sessionservice;

        public SessionController(IsessionService _sessionservice)
        {
            _sessionservice = sessionservice;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var sessions = await _sessionservice.GetAllSessionAsync(ct);
            return View(sessions);
        }
    }
}
