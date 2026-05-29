
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;
using Project.Services;
using System.Security.Cryptography.Xml;
using System.Text.Json.Serialization;

namespace Project
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddControllers(options => options.RespectBrowserAcceptHeader = true)
                .AddJsonOptions(options => options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve);



            var ConnStrSql = builder.Configuration.GetConnectionString("ConnStrSql");
            builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(ConnStrSql));

            builder.Services.AddIdentity<AspNetUser, IdentityRole>(op =>
            {




            }).AddEntityFrameworkStores<ApplicationDbContext>();

            builder.Services.AddSwaggerGen();
            builder.Services.AddScoped<UniversityService>();
            builder.Services.AddScoped<InstitutionService>();
            builder.Services.AddScoped<StudentService>();


            var app = builder.Build();

            
            if (app.Environment.IsDevelopment())
            {
                app.UseSwaggerUI();
                app.UseSwagger();
                app.UseDatabaseErrorPage();
                
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
