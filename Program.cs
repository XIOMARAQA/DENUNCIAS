using DashboardDenuncias.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 🔹 Agregar controladores y vistas
builder.Services.AddControllersWithViews();

// 🔹 Configurar DbContext (con SQL Server y timeout aumentado)
builder.Services.AddDbContext<DataMartContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sql =>
        {
            sql.CommandTimeout(120); // Espera máxima de 120s
            sql.EnableRetryOnFailure(3); // Reintentos ante error de conexión
        }
    ));

// 🔹 Habilitar sesiones (para manejar login)
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // expira en 30 minutos
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// 🔹 Configurar el pipeline HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();  // Necesario para CSS, JS, imágenes
app.UseRouting();

app.UseSession();     
app.UseAuthorization();

// 🔹 Ruta por defecto (inicia en Login)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");

app.Run(); 
