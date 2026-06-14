using GymManagment.BLL.Services.Interfaces;
using GymManagment.BLL.ViewModels.Member;
using GymManagment.BLL.ViewModels.Plan;
using GymManagment.DAL.Models;
using GymManagment.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebApp_MVC01.Models;

namespace GymManagment.BLL.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IUnitOfWork _unitOfWork;
        public PlanService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllAsync(CancellationToken ct = default)
        {
            var plans = await _unitOfWork.GetRepository<Plan>().GetAllAsync(ct: ct);
            if (!plans.Any()) return [];

            
            List<PlanViewModel> planVM = new List<PlanViewModel>();

            foreach (var plan in plans)
            {
                var planViewModel = new PlanViewModel
                {
                    Id = plan.Id,
                    Name = plan.Name,
                    Description=plan.Description,
                    DurationDays = plan.DurationDays,
                    Price = plan.Price,
                    IsActive = plan.IsActive,
                };
                planVM.Add(planViewModel);
            }
            return planVM;
        }

        public async Task<PlanViewModel?> GetPlanDetailsByIdAsync(int planId, CancellationToken ct = default)
        {
 
            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(planId, ct);
            if (plan == null) return null;


            var model = new PlanViewModel
            {
                Id = plan.Id,
                Name = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
                IsActive = plan.IsActive
            };
            
            //var activeMembership = await _unitOfWork.GetRepository<Membership>().FirstOrDefaultAsync(x => x.MemberId == memberId && x.EndDate > DateTime.Now);

            //if (activeMembership != null)
            //{
            //    var activePlan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(activeMembership.PlanId, ct);
            //    model.PlanName = activePlan.Name;
            //    model.MembershipStartDate = activeMembership.CreatedAt.ToShortDateString();
            //    model.MembershipEndDate = activeMembership.EndDate.ToShortDateString();
            //}

            return model;
        }
        

        public async Task<UpdatePlanViewModel> GetPlanToUpdateAsync(int planId, CancellationToken ct)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(planId, ct);
            if (plan == null) return null;

            return new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
                Description = plan.Description

            };
        }

        public async Task<bool> UpdatePlanAsync(int planId, UpdatePlanViewModel model , CancellationToken ct)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(planId, ct);
            if (plan == null) return false;

            var hasActiveMemberships = await _unitOfWork.GetRepository<Membership>().AnyAsync(m => m.PlanId == planId && m.EndDate > DateTime.Now, ct);

            if (hasActiveMemberships) return false;

            plan.Description = model.Description;
            plan.Price = model.Price;
            plan.DurationDays = model.DurationDays;

            _unitOfWork.GetRepository<Plan>().UpdateAsync(plan);
            return await _unitOfWork.SaveChangesAsync() > 0;
        }
    }
}
