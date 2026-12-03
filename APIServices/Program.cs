using Common.Response;
using Common.Services;
using DataHub.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Scalar.AspNetCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<AppDBContext>(opt => opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowMyFrontend",
        policy =>
        {
            policy.WithOrigins("http://192.168.1.7:8282")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

builder.Services.AddOpenApi();

builder.Services.AddScoped<RspUser>();
builder.Services.AddScoped<RspGrp>();
builder.Services.AddScoped<RspGrpDtl>();
builder.Services.AddScoped<RspTran>();
builder.Services.AddScoped<ResponseModel>();
builder.Services.AddScoped<SrvcUser>();
builder.Services.AddScoped<SrvcGrp>();
builder.Services.AddScoped<SrvcGrpDtl>();
builder.Services.AddScoped<SrvcTran>();
builder.Services.AddScoped<RspCommon<BtUser>>();
builder.Services.AddScoped<RspCommon<ResponseModel>>();

string keyString = builder.Configuration["EncryptKey:Key"]!;
string ivString = builder.Configuration["EncryptKey:IV"]!;

// Convert to byte[]
byte[] key = Encoding.UTF8.GetBytes(keyString);
byte[] iv = Encoding.UTF8.GetBytes(ivString);

// Register EncDecSrvc as a singleton or scoped service
builder.Services.AddSingleton(new SrvcToken(key, iv));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
