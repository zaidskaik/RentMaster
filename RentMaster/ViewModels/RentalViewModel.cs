using Microsoft.AspNetCore.Mvc.Rendering;

namespace RentMaster.ViewModels
{
    public class RentalViewModel
    {
        // 1. الخصائص التي سيختارها المستخدم من الواجهة (Inputs)
        public int SelectedCustomerId { get; set; } // تخزين الـ Id للعميل المختار
        public int SelectedEquipmentId { get; set; } // تخزين الـ Id للمعدة المختارة
        public DateTime RentalDate { get; set; } = DateTime.Now;
        public DateTime ReturnDate { get; set; } = DateTime.Now.AddDays(1);

        
        public IEnumerable<SelectListItem>? Customers { get; set; }
        public IEnumerable<SelectListItem>? Equipments { get; set; }
    }
}

