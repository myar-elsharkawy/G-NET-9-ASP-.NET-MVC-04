using GymManagment.BLL.Services.Interfaces;
using GymManagment.BLL.ViewModels.Member;
using GymManagment.BLL.ViewModels.Trainer;
using GymManagment.DAL.Models;
using GymManagment.DAL.Repositories.Classes;
using GymManagment.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using WebApp_MVC01.Models;

namespace GymManagment.BLL.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly IUnitOfWork _unitOfWork;
        public TrainerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel trainer, CancellationToken ct = default)
        {

            // Email exist or not
            var EmailExist = await _unitOfWork.GetRepository<Trainer>().AnyAsync(x => x.Email == trainer.Email);
            // phone exist or not
            var PhoneExist = await _unitOfWork.GetRepository<Trainer>().AnyAsync(x => x.Phone == trainer.Phone);

            if (EmailExist || PhoneExist) return false;

            // Add trainer
            var model = new Trainer()
            {
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Gender = trainer.Gender,
                DateOfBirth = trainer.DateOfBirth,
                Address = new Address()
                {
                    BuildingNumber = trainer.BuildingNumber,
                    City = trainer.City,
                    Street = trainer.Street
                },
                Specialty = trainer.Specialties
            };
            _unitOfWork.GetRepository<Trainer>().AddAsync(model);
            var result = await _unitOfWork.SaveChangesAsync();
            return result > 0;
        
        }

        public async Task<bool> DeleteTrainerAsync(int trainerId, CancellationToken ct)
        {
            // Do the Trainer Have sessions
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(trainerId, ct);
            if (trainer == null) return false;
            //??
            var hasActiveSessions = await _unitOfWork.GetRepository<Session>().AnyAsync(s => s.TrainerId == trainerId && s.Trainer.CreatedAt > DateTime.Now); // exception 
            if (hasActiveSessions) return false;

            _unitOfWork.GetRepository<Trainer>().DeleteAsync(trainer);
            var result = await _unitOfWork.SaveChangesAsync();
            return result > 0;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllAsync(CancellationToken ct = default)
        {
            var trainers = await _unitOfWork.GetRepository<Trainer>().GetAllAsync(ct: ct);
            if (!trainers.Any()) return [];

            // trainer -> view model
            List<TrainerViewModel> trainerVM = new List<TrainerViewModel>();

            foreach (var trainer in trainers)
            {
                var trainerViewModel = new TrainerViewModel
                {
                    Id = trainer.Id,
                    Name = trainer.Name,
                    Email = trainer.Email,
                    Phone = trainer.Phone,
                    Specialties = trainer.Specialty.ToString()

                };
                trainerVM.Add(trainerViewModel);
            }
            return trainerVM;
        }

        public async Task<TrainerViewModel?> GetTrainerDetailsByIdAsync(int trainerId, CancellationToken ct = default)
        {
            // Get member by id
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(trainerId, ct);
            if (trainer == null) return null;

            // Table -> Trainer
            // Return -> TrainerViewModel
            var model = new TrainerViewModel
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                DateOfBirth = trainer.DateOfBirth.ToShortDateString(),
                Gender = trainer.Gender.ToString(),
                Address = $"{trainer.Address.BuildingNumber} - {trainer.Address.Street} - {trainer.Address.City}",
                Specialties = trainer.Specialty.ToString()
            };
            // check if trainer have sessions or not
            //var activeSessions = await _unitOfWork.GetRepository<Session>().FirstOrDefaultAsync(x => x.TrainerId == trainerId && x.EndDate > DateTime.Now);

            //if (activeSessions != null)
            //{
            //    var activePlan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(activeSessions.PlanId, ct);
            //    model. = activePlan.Name;
            //    model.MembershipStartDate = activeSessions.CreatedAt.ToShortDateString();
            //    model.MembershipEndDate = activeSessions.EndDate.ToShortDateString();
            //}

            return model;
        }

        public async Task<TrainerToUpdateViewModel> GetTrainerToUpdateAsync(int trainerId, CancellationToken ct = default)
        {

            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(trainerId, ct);
            if (trainer == null) return null;

            return new TrainerToUpdateViewModel()
            {
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                City = trainer.Address.City,
                Street = trainer.Address.Street,
                BuildingNumber = trainer.Address.BuildingNumber,
                Specialties = trainer.Specialty
                
            };
        }

        public async Task<bool> UpdateTrainerAsync(int id, TrainerToUpdateViewModel model, CancellationToken ct = default)
        {
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(id, ct);

            // Check if other user has the same email or phone
            var EmailExist = await _unitOfWork.GetRepository<Trainer>().AnyAsync(x => x.Email == model.Email && x.Id != id);

            var PhoneExist = await _unitOfWork.GetRepository<Trainer>().AnyAsync(x => x.Phone == model.Phone && x.Id != id);

            if (EmailExist || PhoneExist) return false;
            // Name , Gender , DateOfBirth SHOW ONLY
            trainer.Email = model.Email;
            trainer.Phone = model.Phone;
            trainer.Address.City = model.City;
            trainer.Address.Street = model.Street;
            trainer.Address.BuildingNumber = model.BuildingNumber;
            trainer.Specialty = model.Specialties;
            trainer.UpdatedAt = DateTime.Now; // log the time where it has been updated

            _unitOfWork.GetRepository<Trainer>().UpdateAsync(trainer);
            var result = await _unitOfWork.SaveChangesAsync();
            return result > 0;
        }
    }
}
