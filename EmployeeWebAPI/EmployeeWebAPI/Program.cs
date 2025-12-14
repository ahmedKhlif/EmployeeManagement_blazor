using EmployeeWebAPI.Models;
using EmployeeWebAPI.Models.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("DBConnection")));
builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();

builder. Services. AddCors();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseCors(x => x
.AllowAnyOrigin()
.AllowAnyMethod()
.AllowAnyHeader());


// SEED DATA
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!db.Departments.Any())
    {
        db.Departments.AddRange(new[]
        {
            new MesClasses.Models.Department { DepartmentName = "IT" },
            new MesClasses.Models.Department { DepartmentName = "HR" },
            new MesClasses.Models.Department { DepartmentName = "Finance" }
        });
        db.SaveChanges();
    }
}

app.UseAuthorization();

app.MapControllers();

app.Run();
