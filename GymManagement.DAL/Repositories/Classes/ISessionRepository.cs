namespace GymManagement.DAL.Repositories.Classes
{
    public interface ISessionRepository
    {
        Task GetSessionsWithTrainerAndCategory(CancellationToken ct);
    }
}