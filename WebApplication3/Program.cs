using Microsoft.EntityFrameworkCore;
using WebApplication3.DataBind;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
//builder.Services.AddDbContext<binddata>(options =>options.UseSqlServer)

builder.Services.AddDbContext<binddata>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("chandanconnection")));
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
