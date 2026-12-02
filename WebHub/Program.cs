using Common.HttpServices;
using Common.Services;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

var builder = WebApplication.CreateBuilder(args);

string keyString = builder.Configuration["CryptoSettings:Key"]!;
string ivString = builder.Configuration["CryptoSettings:IV"]!;

byte[] key = Encoding.UTF8.GetBytes(keyString);
byte[] iv = Encoding.UTF8.GetBytes(ivString);

builder.Services.AddSingleton(new SrvcToken(key, iv));

// Add services to the container.
builder.Services.AddControllersWithViews();

// Get the api services url link
var apiUrl = builder.Configuration.GetValue<string>("ApiServices")!;

builder.Services.AddHttpClient<ISrvcHttp, SrvcHttp>(client =>
{
    client.BaseAddress = new Uri(apiUrl);
});

builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(15);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddHttpContextAccessor();

var app = builder.Build();

app.UseSession();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
