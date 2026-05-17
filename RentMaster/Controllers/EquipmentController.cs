using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentMaster.Data;
using RentMaster.Models;

namespace RentMaster.Controllers
{
    [Authorize] // هذا الكود يمنع أي شخص غير مسجل من دخول هذا الكونترولر
    public class EquipmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EquipmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. عرض قائمة المعدات
        public async Task<IActionResult> Index()
        {
            var equipmentList = await _context.Equipments.ToListAsync();
            return View(equipmentList);
        }

        // 2. تفاصيل المعدة
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var equipment = await _context.Equipments
                .FirstOrDefaultAsync(m => m.Id == id);

            if (equipment == null) return NotFound();

            return View(equipment);
        }

        // 3. إضافة معدة - GET
        public IActionResult Create()
        {
            return View();
        }

        // 3. إضافة معدة - POST 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Equipment equipment)
        {
            if (ModelState.IsValid)
            {
                _context.Add(equipment);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(equipment);
        }

        // 4. تعديل المعدة - GET
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var equipment = await _context.Equipments.FindAsync(id);
            if (equipment == null) return NotFound();

            return View(equipment);
        }

        // 4. تعديل المعدة - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Equipment equipment)
        {
            if (id != equipment.Id) return NotFound();

            if (ModelState.IsValid)
            {
                /* try catch for avoid the error message 
                 * which appear for user when some problem is occur*/
                try
                {
                    _context.Update(equipment);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EquipmentExists(equipment.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(equipment);
        }

        // 5. حذف المعدة - GET
        /* the question mark ? its use for avoid the web from crash
         when user do not inter the id meaning its nullable*/
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var equipment = await _context.Equipments
                .FirstOrDefaultAsync(m => m.Id == id);

            if (equipment == null) return NotFound();

            return View(equipment);
        }

        // 5. تأكيد الحذف - POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var equipment = await _context.Equipments.FindAsync(id);
            if (equipment != null)
            {
                _context.Equipments.Remove(equipment);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
        // method for search if the Equipment is exist or not
        private bool EquipmentExists(int id)
        {
            return _context.Equipments.Any(e => e.Id == id);
        }
    }
}

