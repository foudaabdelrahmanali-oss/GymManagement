using GymManagement.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace GymManagement.Controllers
{
    public class PlansController : Controller
    {
        //public IActionResult Test()
        //{
        //    return View();
        //}
    public async Task<IActionResult> Index()
    {
       using GymDbContext context = new GymDbContext();

         var Plans = await context.Plans.ToListAsync();
        return View(Plans);

    }

    }
}
