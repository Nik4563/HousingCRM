using HousingCRM.App.Data;
using HousingCRM.App.Middleware;
using HousingCRM.App.Repositories;
using HousingCRM.App.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddDbContext<AppDbContext>((services, options) =>
    options.UseSqlite(services.GetRequiredService<IConfiguration>().GetConnectionString("HousingCRM")));
builder.Services.AddScoped<RequestRepository>();
builder.Services.AddScoped<DirectoryRepository>();
builder.Services.AddScoped<RequestService>();
builder.Services.AddScoped<DirectoryService>();

var app = builder.Build();
app.UseExceptionHandler();
app.MapControllers();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DbInitializer.InitializeAsync(db);
}

app.Run();

public partial class Program { }
