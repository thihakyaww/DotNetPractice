using EFCorePractice.Models;
using EFCorePractice.Services.Students;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<SchoolDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("SchoolDb")));

builder.Services.AddScoped<StudentService>();

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SchoolDbContext>();
    Console.WriteLine(await db.Database.CanConnectAsync()
        ? "✅ DB connected"
        : "❌ DB failed");
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();



