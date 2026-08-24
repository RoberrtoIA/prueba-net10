
using Microsoft.EntityFrameworkCore;
using PruebaTecnicaAPI.Data;

namespace PruebaTecnicaAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            //builder.Services.AddOpenApi();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                c.IncludeXmlComments(xmlPath);


                // Ordenamiento de "Usuarios" priumero y "Tareas" después
                c.OrderActionsBy(apiDesc =>
                {
                    // 1. Usuarios pesa "1", Tareas pesa "2"
                    var controllerName = apiDesc.ActionDescriptor.RouteValues["controller"];
                    var controllerWeight = controllerName == "Usuarios" ? 1 : 2;

                    var methodWeight = apiDesc.HttpMethod switch
                    {
                        "GET" => 1,
                        "POST" => 2,
                        "PUT" => 3,
                        "DELETE" => 4,
                        _ => 5
                    };

                    return $"{controllerWeight}_{methodWeight}_{apiDesc.RelativePath}";
                });
            });

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                dbContext.Database.Migrate();
            }

            // Configure the HTTP request pipeline.
            //if (app.Environment.IsDevelopment())
            //{
            //    app.MapOpenApi();
            //}

            if (app.Environment.IsDevelopment())
            {
            }
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Prueba API V1");
                    // Seteamos la ruta a /api-docs
                    c.RoutePrefix = "api-docs";
                });

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
