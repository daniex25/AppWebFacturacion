using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AppWebFacturacion.Data;
using AppWebFacturacion.Areas.Identity.Data.Interface;
using AppWebFacturacion.Areas.Identity.Data.AccesoDatos;
var builder = WebApplication.CreateBuilder(args);
//Cambiamos a DefaultConnection, para eso Install-Package Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore -Version 9.0.9 en la consola de administrador de paquetes
var connectionString = builder.Configuration.GetConnectionString("AppWebFacturacionContextConnection") ?? throw new InvalidOperationException("Connection string 'AppWebFacturacionContextConnection' not found.");;

builder.Services.AddDbContext<AppWebFacturacionContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter(); //Agregamos esto

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false).AddEntityFrameworkStores<AppWebFacturacionContext>();


builder.Services.AddControllersWithViews();
//Agregaremos para la inyeccion de dependencias
builder.Services.AddSingleton<ClienteIDA, ClienteDA>();
builder.Services.AddSingleton<ProductoIDA,ProductoDA>();
builder.Services.AddSingleton<RegistroIDA, RegistroDA>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

//por si no funciona: Agregar para que funcione la autenticacion
//app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

//Agregamos para el login
app.MapRazorPages()
   .WithStaticAssets();


app.Run();
