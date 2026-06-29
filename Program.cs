using Microsoft.EntityFrameworkCore;
using RepLog.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Setup Koneksi SQLite
var connectionString = "Data Source=RepLog.db";
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

// 2. Tambahkan layanan MVC ke Container
builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();

var app = builder.Build();

// 3. Konfigurasi HTTP Request Pipeline (Middleware bawaan ASP.NET)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Workout/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// 4. Atur Routing agar langsung membuka halaman Workout saat pertama dijalankan
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Workout}/{action=Index}/{id?}");

// 5. JALANKAN APLIKASI (Ini baris paling krusial yang hilang!)
app.Run();