using Microsoft.EntityFrameworkCore;
using DaycareManagementApi.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.
    GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.MapControllers();

app.MapGet("/db-connection", (AppDbContext db) =>
{
    try
    {
        return db.Database.CanConnect()
            ? Results.Ok("Database connected successfully!")
            : Results.BadRequest("Database connection failed!");
    }
    catch (Exception ex)
    {
        return Results.BadRequest(ex.ToString());
    }
});

app.Run();