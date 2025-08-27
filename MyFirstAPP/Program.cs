using DAL;
using FluentAssertions.Common;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MyFirstAPP.DAL;
using DAL.Entities;
using MyFirstAPP.DAL.Services;

namespace MyFirstAPP
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            //Hot reload اضفت عشان
            builder.Services.AddControllersWithViews()
                .AddRazorRuntimeCompilation();
            //end 

            //con to DB

            string conStr = builder.Configuration.GetSection("ConnectionStrings")["MyConn"];
            builder.Services.AddDbContext<DbCtx>(options => options.UseSqlServer(conStr));

            builder.Services.AddTransient<IUserService, UserService>();
            builder.Services.AddTransient<ICustomerService, CustomerService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment() == false)
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");


            app.Run();
        }
    }
}
