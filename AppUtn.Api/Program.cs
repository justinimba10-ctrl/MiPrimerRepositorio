using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AppUtn.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var connectionString = builder.Configuration.GetConnectionString("PostgreSQL") ?? throw new InvalidOperationException("Connection string 'AppUtnApiContext' not found.");

            builder.Services.AddDbContext<AppUtnApiContext>(
                //options => options.UseSqlServer(connectionString) //SQL
                options => options.UseNpgsql(connectionString)    //POSTGRE
                //options => options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)) //MARIA DB
                //options => options.UseOracle(connectionString)      //ORACLE DATABASE
                );

            // Add services to the container.

            builder.Services.
                AddControllers()
                //PARA MANEJAR Y SOLCUIONA EL PROBLEMA DE GENERACIN DE TEXTO JSON CON CICLOS INFINITOS
                .AddNewtonsoftJson(
                    options => options.SerializerSettings.ReferenceLoopHandling = 
                                Newtonsoft.Json.ReferenceLoopHandling.Ignore

                );
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            
                app.UseSwagger();
                app.UseSwaggerUI();

            app.MapGet("/", () => Results.Redirect("/swagger"));
            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
