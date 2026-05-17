using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RentMaster.ViewModels;

namespace RentMaster.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        // حقن الخدمات المسؤولية عن إدارة المستخدمين وتسجيل الدخول
        public AccountController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // --- 1. التسجيل (Register) ---

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                // إنشاء كائن المستخدم الجديد
                var user = new IdentityUser { UserName = model.Email, Email = model.Email };

                // محاولة إنشاء المستخدم في قاعدة بيانات SQL Server
                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    // تسجيل الدخول تلقائياً بعد نجاح التسجيل
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Home");
                }

                // عرض الأخطاء (مثل: كلمة السر ضعيفة أو الإيميل مستخدم)
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return View(model);
        }

        // --- 2. تسجيل الدخول (Login) ---

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // التحقق من الإيميل وكلمة السر وإنشاء جلسة (Session)
                var result = await _signInManager.PasswordSignInAsync(
                    model.Email,
                    model.Password,
                    model.RememberMe,
                    lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            }
            return View(model);
        }

        // --- 3. تسجيل الخروج (Logout) ---

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
