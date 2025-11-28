using Biblioteca_ProyectoFinal.Components;
using Biblioteca_ProyectoFinal.Data;
using Biblioteca_ProyectoFinal.Servicios;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContext<BibliotecaContexto>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("ConexionBiblioteca"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("ConexionBiblioteca"))
    ));

builder.Services.AddScoped<AutorRepositorio>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}

app.UseStaticFiles();
app.UseAntiforgery();

// Monta tu app Razor
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
