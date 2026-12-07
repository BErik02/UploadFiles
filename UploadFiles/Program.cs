using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using UploadFiles.Models;
using UploadFiles.Services;
using UploadFiles.Services.Interfaces;


namespace UploadFiles
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var connectionString = builder.Configuration.GetConnectionString("Mysql")
                ?? throw new InvalidOperationException("A Mysql connection string nincs konfigurálva.");

            builder.Services.AddDbContext<FilestoreContext>(options =>
            {
                options.UseMySQL(connectionString);
            });

            builder.Services.AddScoped<IUploadFile, UploadFile>();

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
