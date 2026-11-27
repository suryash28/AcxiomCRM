using Microsoft.AspNetCore.Authentication;
using AcxiomCRM.Data;
using AcxiomCRM.Models;
using AcxiomCRM.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.RateLimiting;
var b=WebApplication.CreateBuilder(args);
b.Services.AddDbContext<ApplicationDbContext>(o=>o.UseSqlServer(b.Configuration.GetConnectionString("DefaultConnection")));
b.Services.AddDefaultIdentity<ApplicationUser>(o=>{o.SignIn.RequireConfirmedAccount=false;o.Password.RequiredLength=8;o.Lockout.MaxFailedAccessAttempts=5;o.Lockout.DefaultLockoutTimeSpan=TimeSpan.FromMinutes(15);o.User.RequireUniqueEmail=true;}).AddRoles<IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>();
b.Services.ConfigureApplicationCookie(o=>{o.LoginPath="/Account/Login";o.AccessDeniedPath="/Account/Denied";o.Cookie.HttpOnly=true;o.Cookie.SecurePolicy=CookieSecurePolicy.SameAsRequest;o.SlidingExpiration=true;o.Events.OnRedirectToLogin=c=>{if(c.Request.Path.StartsWithSegments("/api")){c.Response.StatusCode=401;return Task.CompletedTask;}c.Response.Redirect(c.RedirectUri);return Task.CompletedTask;};o.Events.OnRedirectToAccessDenied=c=>{if(c.Request.Path.StartsWithSegments("/api")){c.Response.StatusCode=403;return Task.CompletedTask;}c.Response.Redirect(c.RedirectUri);return Task.CompletedTask;};});
b.Services.AddAuthorization(o=>o.FallbackPolicy=new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
b.Services.AddControllersWithViews(o=>o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));b.Services.AddRazorPages();b.Services.AddHttpContextAccessor();b.Services.AddScoped<CrmService>();
b.Services.AddRateLimiter(o=>o.GlobalLimiter=PartitionedRateLimiter.Create<HttpContext,string>(c=>RateLimitPartition.GetFixedWindowLimiter(c.Connection.RemoteIpAddress?.ToString()??"unknown",_=>new FixedWindowRateLimiterOptions{PermitLimit=120,Window=TimeSpan.FromMinutes(1)})));
var app=b.Build();if(!app.Environment.IsDevelopment()){app.UseExceptionHandler("/Dashboard/Error");app.UseHsts();}app.UseHttpsRedirection();app.UseStaticFiles();app.UseRouting();app.UseRateLimiter();app.UseAuthentication();app.Use(async (context,next)=>{if(context.User.Identity?.IsAuthenticated==true){var manager=context.RequestServices.GetRequiredService<UserManager<ApplicationUser>>();var user=await manager.GetUserAsync(context.User);if(user==null||!user.IsActive){await context.SignOutAsync(IdentityConstants.ApplicationScheme);context.User=new System.Security.Claims.ClaimsPrincipal(new System.Security.Claims.ClaimsIdentity());}}await next();});app.UseAuthorization();app.MapControllerRoute("default","{controller=Dashboard}/{action=Index}/{id?}");
using(var scope=app.Services.CreateScope()){await DbInitializer.Initialize(scope.ServiceProvider);}
app.Run();
