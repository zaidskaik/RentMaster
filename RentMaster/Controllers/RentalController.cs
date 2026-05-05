using Microsoft.AspNetCore.Mvc;

namespace RentMaster.Controllers
{
    public class RentalController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
