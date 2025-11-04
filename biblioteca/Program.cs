using biblioteca.Data;
using biblioteca.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// Servicios de ejemplo (mock)
builder.Services.AddSingleton<WeatherForecastService>();

// Servicios del sistema de biblioteca
builder.Services.AddSingleton<LibroService>();
builder.Services.AddSingleton<AutorService>();
builder.Services.AddSingleton<CategoriaService>();
builder.Services.AddSingleton<PrestamoService>();

// TODO: Cuando se configure la base de datos, reemplazar los servicios mock con:
// builder.Services.AddDbContext<ApplicationDbContext>(options =>
//     options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
// builder.Services.AddScoped<ILibroService, LibroService>();
// builder.Services.AddScoped<IAutorService, AutorService>();
// builder.Services.AddScoped<ICategoriaService, CategoriaService>();
// builder.Services.AddScoped<IPrestamoService, PrestamoService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Error");
	// The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
	app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
