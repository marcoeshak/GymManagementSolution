using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.Trainers;
using GymManagement.DAL.Models;
using GymManagement.DAL.Repositories.Interfaces;

namespace GymManagement.BLL.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;

        public TrainerService(ITrainerRepository trainerRepository)
        {
            _trainerRepository = trainerRepository;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct: ct);

            return trainers.Select(trainer => new TrainerViewModel
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Gender = trainer.Gender.ToString(),
                Specialty = trainer.Specialty.ToString(),
                HireDate = trainer.CreatedAt.ToString("yyyy-MM-dd")
            });
        }

        public async Task<TrainerViewModel?> GetTrainerDetailsAsync(int trainerId, CancellationToken ct)
        {
            var trainer = await _trainerRepository.GetByIdAsync(trainerId, ct);

            if (trainer is null) return null;

            return new TrainerViewModel
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Gender = trainer.Gender.ToString(),
                Specialty = trainer.Specialty.ToString(),
                HireDate = trainer.CreatedAt.ToString("yyyy-MM-dd"),
                DateOfBirth = trainer.DateOfBirth.ToString(),
                Address = $"{trainer.Address.BuildingNumber} - {trainer.Address.Street} - {trainer.Address.City}"
            };
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct)
        {
            var emailExists = await _trainerRepository.AnyAsync(t => t.Email == model.Email, ct);
            var phoneExists = await _trainerRepository.AnyAsync(t => t.Phone == model.Phone, ct);

            if (emailExists || phoneExists) return false;

            var trainer = new Trainer
            {
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                Specialty = model.Specialty,
                Address = new Address
                {
                    BuildingNumber = model.BuildingNumber,
                    Street = model.Street,
                    City = model.City
                }
            };

            var count = await _trainerRepository.AddAsync(trainer, ct);
            return count > 0;
        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int trainerId, CancellationToken ct)
        {
            var trainer = await _trainerRepository.GetByIdAsync(trainerId, ct);

            if (trainer is null) return null;

            return new TrainerToUpdateViewModel
            {
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Gender = trainer.Gender,
                Specialty = trainer.Specialty,
                BuildingNumber = trainer.Address.BuildingNumber,
                Street = trainer.Address.Street,
                City = trainer.Address.City
            };
        }

        public async Task<bool> UpdateTrainerAsync(int trainerId, TrainerToUpdateViewModel model, CancellationToken ct)
        {
            var trainer = await _trainerRepository.GetByIdAsync(trainerId, ct);

            if (trainer is null) return false;

            // Exclude current trainer from duplicate checks
            var emailExists = await _trainerRepository.AnyAsync(t => t.Email == model.Email && t.Id != trainerId, ct);
            var phoneExists = await _trainerRepository.AnyAsync(t => t.Phone == model.Phone && t.Id != trainerId, ct);

            if (emailExists || phoneExists) return false;

            trainer.Name = model.Name;
            trainer.Email = model.Email;
            trainer.Phone = model.Phone;
            trainer.Gender = model.Gender;
            trainer.Specialty = model.Specialty;
            trainer.UpdatedAt = DateTime.UtcNow;
            trainer.Address.BuildingNumber = model.BuildingNumber;
            trainer.Address.Street = model.Street;
            trainer.Address.City = model.City;

            var count = await _trainerRepository.UpdateAsync(trainer, ct);
            return count > 0;
        }

        public async Task<bool> DeleteTrainerAsync(int trainerId, CancellationToken ct)
        {
            var trainer = await _trainerRepository.GetByIdAsync(trainerId, ct);

            if (trainer is null) return false;

            var count = await _trainerRepository.DeleteAsync(trainer, ct);
            return count > 0;
        }
    }
}
