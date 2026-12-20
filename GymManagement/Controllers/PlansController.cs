using GymManagement.Contexts;
using GymManagement.Entities;
using GymManagement.Repositories.Classes;
using GymManagement.Repositories.Interfaces;
using GymManagement.Servieces.Interfaces;
using GymManagement.ViewModel.Plans;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace GymManagement.Controllers
{
    public class PlansController : Controller
    {
        private readonly IPlanService planService;

        public PlansController(IPlanService planService)
             
            
        {
            this.planService = planService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {

            var planViewModel = await planService.GetAllPlansAsync();
            return View(planViewModel);
        }


        [HttpGet]  
        public async Task<IActionResult> Edit(int Id, CancellationToken ct = default)
        {
            var planViewModel = await planService.GetPlanToUpdateAsync(Id, ct);
            if (planViewModel is null)
            {
                TempData["ErrorMessage"] = "This Plan Cannot Be Updated";
                return RedirectToAction("Index");
            }
            return View(planViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(plan);

            var result = await planService.EditPlanAsync(id, plan, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction("Index");

            }
            else
            {
                ModelState.AddModelError(string.Empty, "Plan failed to be updated!");
                return View(plan);

            }

        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct = default)
        {
           var result = await planService.ToggelActivationAsync(id, ct);
            if (result)
                TempData["SuccessMessage"] = "Plan Status Changed";
            else
                TempData["ErrorMessage"] = "Failed To Changed Plan Status";
            return RedirectToAction("Index");
        }

    }
}
