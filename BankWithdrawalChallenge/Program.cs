using Amazon;
using Amazon.SimpleNotificationService;
using BankWithdrawalChallenge.Interface;
using BankWithdrawalChallenge.Service;
using Microsoft.Data.SqlClient;
using System.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAWSService<IAmazonSimpleNotificationService>();

builder.Services.AddScoped<IWithdrawalEventPublisher, SnsWithdrawalEventPublisher>();
builder.Services.AddScoped<IBankAccountService, BankAccountService>();


builder.Services.AddScoped<IDbConnection>(sp =>
    new SqlConnection(builder.Configuration.GetConnectionString("DefaultConnection")));
// Add services to the container.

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

