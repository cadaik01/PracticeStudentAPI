using Microsoft.EntityFrameworkCore;
using PracticeStudentAPI.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
//1. Controllers
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

//2. Swagger (for testing API)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//3. Register DbContext with SQL server
builder.Services. AddDbContext<CatalogDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("CatalogDb")));

//4. CORS: allow React (Vite) client to call this API
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactClient", policy =>
    policy.WithOrigins("htpp://localhost:5173")
    .AllowAnyHeader()
    .AllowAnyMethod());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
