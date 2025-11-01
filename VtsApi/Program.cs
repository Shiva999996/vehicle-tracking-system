using Microsoft.EntityFrameworkCore;
using VtsApi.Data;
using Microsoft.OpenApi.Models;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

//  Enable HTTP logging 
builder.Services.AddHttpLogging(_ => { });

//  Configure CORS 
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

//  Add Controllers with JSON options
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Prevent circular reference between User ↔ Vehicle
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;

        // Ignore null fields in JSON
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;

        //  FIX: Allow case-insensitive property mapping (important for Angular)
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    });

//  Configure Database (SQLite)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

//  Swagger configuration
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "VTS API",
        Version = "v1",
        Description = "Vehicle Tracking System API"
    });
});

var app = builder.Build();

//  Enable CORS before routing
app.UseCors("AllowAngularApp");

//  Enable Swagger (development only)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "VTS API v1");
        c.RoutePrefix = string.Empty; // Swagger at http://localhost:5132/
    });
}

//  Middleware pipeline
app.UseHttpsRedirection();
app.UseHttpLogging();
app.UseAuthorization();
app.MapControllers();
app.Run();
