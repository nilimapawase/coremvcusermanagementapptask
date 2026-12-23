using CoreMvcUserManagementAppTaskUsingEF.Models;
using CoreMvcUserManagementAppTaskUsingEF.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

//builder use for add service and user service 
// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();

// register service using builder to give memory to userdbcontext and extra service and user service and use in overall project.
//create service (builder) to give connectionstring to contextdb.
//configuration for accessing appsetting.json file and get connection string from it and give to contextdb.

builder.Services.AddDbContext<UserTaskDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("MyCon"));
});
builder.Services.AddTransient<IUserService, UserService>();
builder.Services.AddTransient<IExtraService, ExtraService>();

//add session means register and use below

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(10);
});
builder.Services.AddTransient<IHttpContextAccessor, HttpContextAccessor>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();


//use session

app.UseSession();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Course}/{action=Login}/{id?}");

app.Run();
