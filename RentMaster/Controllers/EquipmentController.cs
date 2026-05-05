using Microsoft.AspNetCore.Mvc;

namespace RentMaster.Controllers
{
    public class EquipmentController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
