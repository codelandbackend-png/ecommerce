using BLL.Abstract;
using BLL.Concrete;
using BLL.Mapper;
using DAL.Abstract;
using DAL.Concrete;
using DAL.Database;
using DAL.Extension;
using Entities.TableModels.Membership;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();



#region DatabaseIdentity
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("localDb"));
});

builder.Services.AddIdentity<AppUser, AppRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();
#endregion

//Singleton 
//Scoped
//Transient  
builder.Services.AddScoped<ICategoryDal, CategoryDal>();
builder.Services.AddScoped<IProductDal, ProductDal>();
builder.Services.AddScoped<ICategoryService, CategoryManager>();
builder.Services.AddScoped<IProductService, ProductManager>();
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<Map>();
});






#region    Security
builder.Services.Configure<IdentityOptions>(cfg =>
{
    cfg.Password.RequireDigit = true;
    cfg.Password.RequireUppercase = true;
    cfg.Password.RequireLowercase = true;
    cfg.Password.RequireNonAlphanumeric = true;

    cfg.User.RequireUniqueEmail = true;

    cfg.Lockout.MaxFailedAccessAttempts = 5;
    cfg.Lockout.DefaultLockoutTimeSpan = new TimeSpan(0, 2, 0);
});

builder.Services.Configure<CookiePolicyOptions>(options =>
{
    options.CheckConsentNeeded = context => true;
    options.MinimumSameSitePolicy = SameSiteMode.None;
});

builder.Services.ConfigureApplicationCookie(cfg =>
{
    cfg.LoginPath = "/Auth/Login";

    cfg.ExpireTimeSpan = new TimeSpan(5, 0, 0);
    cfg.Cookie.Name = "Name";
});
#endregion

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

app.UseAuthentication();
app.UseAuthorization();

// AREA route
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
);

// Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

#region SeedData
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    SeedDatabaseUser.SeedMembership(app);
}
#endregion


app.Run();
