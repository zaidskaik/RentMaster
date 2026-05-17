using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RentMaster.Data;
using RentMaster.Models;
using RentMaster.ViewModels;

namespace RentMaster.Controllers
{
    public class RentalController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RentalController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. عرض قائمة جميع عمليات التأجير
        public async Task<IActionResult> Index()
        {
            // جلب البيانات مع ربط جداول العملاء والمعدات لعرض أسمائهم بدلاً من أرقامهم
            var transactions = await _context.RentalTransactions
                .Include(rt => rt.Customer)
                .Include(rt => rt.Equipment)
                .ToListAsync();
            return View(transactions);
        }

        // 2. إضافة عملية تأجير جديدة - GET
        public async Task<IActionResult> Create()
        {
            var viewModel = new RentalViewModel
            {
                // تعبئة قائمة العملاء لتحويلها لخيارات في القائمة المنسدلة (Dropdown)
                Customers = await _context.Customers
                    .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.FullName })
                    .ToListAsync(),

                // تعبئة قائمة المعدات المتاحة فقط لضمان عدم تأجير معدة محجوزة
                Equipments = await _context.Equipments
                    .Where(e => e.IsAvailable)// فلترة لعرض المتاح فقط
                    /*to make simple view the (Text for user )
                     * (value for hidden to send to controller) & this is for dropdown*/
                    .Select(e => new SelectListItem { Value = e.Id.ToString(), Text = e.Name })
                    .ToListAsync()
            };

            return View(viewModel);
        }

        // 2. إضافة عملية تأجير جديدة - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RentalViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                // جلب بيانات المعدة للحصول على السعر اليومي (DailyRate) من قاعدة البيانات
                var equipment = await _context.Equipments.FindAsync(viewModel.SelectedEquipmentId);

                if (equipment != null && equipment.IsAvailable)
                {
                    // تحويل البيانات من الـ ViewModel إلى الـ Model الأصلي (RentalTransaction)
                    var transaction = new RentalTransaction
                    {
                        CustomerId = viewModel.SelectedCustomerId,
                        EquipmentId = viewModel.SelectedEquipmentId,
                        RentalDate = viewModel.RentalDate,
                        ReturnDate = viewModel.ReturnDate
                    };

                    // حساب السعر الإجمالي بناءً على الأيام والسعر اليومي للمعدة
                    transaction.CalculateTotal(equipment.DailyRate);

                    // تحديث حالة المعدة في النظام لتصبح غير متاحة (IsAvailable = false)
                    equipment.IsAvailable = false;

                    _context.Add(transaction);
                    await _context.SaveChangesAsync();

                    return RedirectToAction(nameof(Index));
                }
            }

            // في حال وجود خطأ في البيانات، نعيد تعبئة القوائم المنسدلة قبل العودة للـ View
            viewModel.Customers = await _context.Customers
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.FullName })
                .ToListAsync();
            viewModel.Equipments = await _context.Equipments
                .Where(e => e.IsAvailable)
                .Select(e => new SelectListItem { Value = e.Id.ToString(), Text = e.Name })
                .ToListAsync();

            return View(viewModel);
        }

        // 3. إنهاء عملية التأجير وإعادة المعدة لتصبح متاحة
        [HttpPost]
        public async Task<IActionResult> ReturnEquipment(int id)
        {
            var transaction = await _context.RentalTransactions
                .Include(rt => rt.Equipment)
                .FirstOrDefaultAsync(rt => rt.Id == id);

            if (transaction != null)
            {
                // تغيير حالة المعدة إلى متاحة (True) لتظهر في القائمة مرة أخرى
                transaction.Equipment.IsAvailable = true;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
