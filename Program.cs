using MvcApi.Helper;
using MvcApi.Services;
using MvcApi.Services.Interfaces;
using MvcApp.Services;
using System.Net.Http.Headers;
using Serilog;
using static System.Net.WebRequestMethods;
using Serilog.Events;
using MyWebAppApi.Middlewares;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMemoryCache();

builder.Services.AddSession( option=>{
    option.IdleTimeout = TimeSpan.FromMinutes(30);
    option.Cookie.HttpOnly = true;
    option.Cookie.IsEssential = true;

});

builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<JwtHandler>();

builder.Services.AddHttpClient<IApiClient, ApiClient>(option =>
{
    option.BaseAddress = new Uri(builder.Configuration["API:BaseUrl"] ?? "https://localhost:7180/api/");
    option.Timeout = TimeSpan.FromSeconds(30);
    option.DefaultRequestHeaders.Accept.Clear();
    option.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

})
.AddHttpMessageHandler<JwtHandler>();

builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAdminServices, AdminServices>();

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

builder.Services.AddSerilog();

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("System", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Async(x => x.File(
        path: "Logs/log-.txt",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 31,
        shared: true,
        outputTemplate:
                "{Timestamp:yyyy-MM-dd HH:mm:ss} | {Level:u3} | {Message:1j}{NewLine}{Exception}"
        )).CreateLogger();




var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseExceptionMiddleware();

app.UseSerilogRequestLogging();


app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSession();

app.UseAuthorization();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
