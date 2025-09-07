using ExpenseTrackAPP.DB;
using ExpenseTrackAPP.Repository;
using ExpenseTrackAPP.Service;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Register Repositories
builder.Services.AddScoped<IExpenseRepository, ExpenseRepository>();
// Register Services
builder.Services.AddScoped<IExpenseService, ExpenseService>();



builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();  // Required for Swagger
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Expense Tracker API V1");
        c.RoutePrefix = string.Empty;  // Swagger available at root URL
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
