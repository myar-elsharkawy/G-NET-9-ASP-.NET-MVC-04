using GymManagment.BLL.ViewModels.Member;
using GymManagment.BLL.ViewModels.Plan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.BLL.Services.Interfaces
{
    public interface IPlanService
    {
        public Task<IEnumerable<PlanViewModel>> GetAllAsync(CancellationToken ct = default);
        public  Task<PlanViewModel?> GetPlanDetailsByIdAsync(int memberId, CancellationToken ct = default);
        public Task<UpdatePlanViewModel> GetPlanToUpdateAsync(int planId, CancellationToken ct);

        public Task<bool> UpdatePlanAsync(int planId, UpdatePlanViewModel model , CancellationToken ct);
    }
}
