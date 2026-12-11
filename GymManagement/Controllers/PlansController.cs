using GymManagement.Contexts;
using GymManagement.Entities;
using GymManagement.Repositories.Classes;
using GymManagement.Repositories.Interfaces;
using GymManagement.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace GymManagement.Controllers
{
    public class PlansController : Controller
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;
        public PlansController(IPlanRepository planRepository , IMemberShipRepository memberShipRepository)
        {
            _planRepository = planRepository;
            _memberShipRepository = memberShipRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);
            var planViewModel = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive,
                Price = p.Price,
            });

            return View(planViewModel);
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int Id , CancellationToken ct = default)
        {
           var plan = await _planRepository.GetByIdAsync(Id, ct);
            if(plan == null || !plan.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }
            var flag = await _memberShipRepository.AnyAsync(M => M.PlanId == Id && M.EndDate >DateTime.Now , ct);
            if(flag)
            {
                return RedirectToAction(nameof(Index));
            }

            var planViewModel = new EditPlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
            };

            return View(planViewModel);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Edit(int id,EditPlanViewModel plan, CancellationToken ct = default)
        {
            if(!ModelState.IsValid) return View(plan); 

            var planFromDb = await _planRepository.GetByIdAsync(id, ct);
            if (planFromDb == null || !planFromDb.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }
            var flag = await _memberShipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (flag)
            {
                return RedirectToAction(nameof(Index));
            }
            planFromDb.Price = plan.Price;
            planFromDb.DurationDays = plan.DurationDays;
            planFromDb.Description = plan.Description;
            planFromDb.UpdatAt = DateTime.Now;

           var result = await _planRepository.UpdateAsync(ct);
            if(result > 0)
            {
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(String.Empty, "Failed To Edit Plan ");
            return View(plan);
        }

    } 
}
