using System.Reflection;
using Meeting.Domain.Interfaces;
using Meeting.Infrastructure.Data;
using Meeting.Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Serilog;
using MediatR;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);

// 1. Cấu hình Serilog (Logging)
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();
builder.Host.UseSerilog();

// 2. Thêm các dịch vụ vào Container (Dependency Injection)
builder.Services.AddControllers();

// 3. Cấu hình Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "MeetingSystem API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
});

// 4. Đăng ký tầng Infrastructure
// builder.Services.AddDbContext<MeetingDbContext>(options =>
//     options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Đăng ký Repositories (Ví dụ: IMeetingRepository)
// builder.Services.AddScoped<IMeetingRepository, MeetingRepository>();

// 5. Đăng ký tầng Application (MediatR, AutoMapper, FluentValidation)
// builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Meeting.Application.AssemblyReference).Assembly));
// builder.Services.AddAutoMapper(typeof(Meeting.Application.AssemblyReference).Assembly);
// builder.Services.AddValidatorsFromAssembly(typeof(Meeting.Application.AssemblyReference).Assembly);

// 6. Cấu hình CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("DefaultPolicy", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// 7. Cấu hình HTTP request pipeline (Middleware)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("DefaultPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

try
{
    Log.Information("Starting web host");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Host terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
