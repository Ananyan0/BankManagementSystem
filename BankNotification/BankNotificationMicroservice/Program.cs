using BankNotificationMicroservice.Application.Interfaces.RepositoryInterfaces;
using BankNotificationMicroservice.Application.Interfaces.ServiceInterfaces;
using BankNotificationMicroservice.Application.Services;
using BankNotificationMicroservice.Infrastructure.Data;
using BankNotificationMicroservice.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient("AccountService", client =>
{
    client.BaseAddress = new Uri("http://localhost:5202/api/"); 
});

// Add services to the container.
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IAccountHttpClientService, AccountHttpClientService>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();

////
builder.Services.AddDbContext<NotificationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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
