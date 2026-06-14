using GymManagment.BLL.ViewModels.Member;
using GymManagment.BLL.ViewModels.Trainer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.BLL.Services.Interfaces
{
    public interface ITrainerService
    {
        // Get All Trainers
        Task<IEnumerable<TrainerViewModel>> GetAllAsync(CancellationToken ct = default);

        // Create Trainer
        Task<bool> CreateTrainerAsync(CreateTrainerViewModel trainer, CancellationToken ct = default);

        // Get Trainer Details
        Task<TrainerViewModel?> GetTrainerDetailsByIdAsync(int trainerId, CancellationToken ct = default);

        // Show the Trainer edit form
        Task<TrainerToUpdateViewModel> GetTrainerToUpdateAsync(int trainerId, CancellationToken ct = default);


        // Update Trainer Details
        Task<bool> UpdateTrainerAsync(int id, TrainerToUpdateViewModel model, CancellationToken ct = default);

        // Delete Trainer
        Task<bool> DeleteTrainerAsync(int trainerId, CancellationToken ct);

    }
}
