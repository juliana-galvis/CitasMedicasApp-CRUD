using CitasMedicasApp.Services;

var builder = WebApplication.CreateBuilder(args);

// ── Servicios ────────────────────────────────────────────────────────────
builder.Services.AddControllersWithViews();

// Registrar el servicio en memoria como Singleton
// (los datos persisten mientras la app esté corriendo)
builder.Services.AddSingleton<InMemoryDataService>();

var app = builder.Build();

// ── Pipeline ─────────────────────────────────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
