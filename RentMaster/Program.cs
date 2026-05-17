using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using RentMaster.Data;

var builder = WebApplication.CreateBuilder(args);

// إضافة خدمات الـ MVC
builder.Services.AddControllersWithViews();

// إعداد قاعدة البيانات
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// إضافة خدمات الـ Identity الأساسية
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// تفعيل التحقق من الهوية والصلاحيات (الترتيب ضروري)
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();