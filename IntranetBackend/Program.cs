using IntranetBackend.Data;
using IntranetBackend.Services;
using Microsoft.EntityFrameworkCore;

/*
docker compose up -d

dotnet ef migrations add [migration_name]
dotnet ef database update
*/

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("Database"));
});

builder.Services.AddControllers();

builder.Services.AddScoped<UserService>();

var app = builder.Build();

app.MapControllers();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
}

app.Run();
