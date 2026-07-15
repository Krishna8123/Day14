
using CRUD_WebAPI_Async.Data;
using Microsoft.EntityFrameworkCore;

namespace CRUD_WebAPI_Async
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            //builder.Services.AddOpenApi()
            builder.Services.AddDbContext<EmployeeDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            /*
            builder.Services.AddTransient<EmployeeDbContext>();
            builder.Services.AddTransient<IEmployeeRepository, EmployeeRepoImpl>();*/
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                //app.MapOpenApi();
                app.UseSwaggerUI();
                app.UseSwagger();
            }

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
