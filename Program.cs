using FittingManagerAPI.Data;
using FittingManagerAPI.Security.Authorization;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddHttpClient(); 
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<FittingDbContext>(options =>
    options.UseSqlServer(connectionString));

// This is the corrected section
builder.Services.AddControllers(options =>
{
    options.Filters.Add<ApiKeyAuthFilter>();
});

builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // Swagger is still commented out, which is fine for now
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();