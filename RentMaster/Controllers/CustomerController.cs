using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentMaster.Data;
using RentMaster.Models;

namespace RentMaster.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CustomerController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. عرض قائمة العملاء
        public async Task<IActionResult> Index()
        {
            // استرجاع قائمة العملاء من قاعدة البيانات
            var customers = await _context.Customers.ToListAsync();
            return View(customers);
        }

        // 2. عرض تفاصيل عميل محدد وسجل تأجيراته
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            // جلب العميل مع تضمين قائمة عمليات التأجير الخاصة به (Include)
            var customer = await _context.Customers
                .Include(c => c.RentalTransactions)// لجلب السجلات المرتبطة بالعميل 
                .ThenInclude(rt => rt.Equipment) // لجلب اسم المعدة التي استأجرها أيضاً
                .FirstOrDefaultAsync(m => m.Id == id);// نبحث عن العميل الذي يطابق ال id 

            if (customer == null) return NotFound();

            return View(customer);
        }

        // 3. إضافة عميل جديد - GET
        public IActionResult Create()
        {
            return View();
        }

        // 3. إضافة عميل جديد - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer customer)
        {
            if (ModelState.IsValid)
            {
                _context.Add(customer);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }

        // 4. تعديل بيانات عميل - GET
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return NotFound();

            return View(customer);
        }

        // 4. تعديل بيانات عميل - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Customer customer)
        {
            if (id != customer.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(customer);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CustomerExists(customer.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }

        // 5. حذف عميل - GET
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var customer = await _context.Customers
                .FirstOrDefaultAsync(m => m.Id == id);

            if (customer == null) return NotFound();

            return View(customer);
        }

        // 5. تأكيد الحذف - POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer != null)
            {
                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool CustomerExists(int id)
        {
            return _context.Customers.Any(e => e.Id == id);
        }
    }
}
