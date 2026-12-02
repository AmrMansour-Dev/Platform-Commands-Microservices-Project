using Microsoft.EntityFrameworkCore;
using PlatformService.Models;

namespace PlatformService.Data
{
    public static class PrepDB
    {
        public static void PrepPopultion(IApplicationBuilder app, bool isProd)
        {
            using(var ServiceScope = app.ApplicationServices.CreateScope())
            {
                SeedData(ServiceScope.ServiceProvider.GetRequiredService<AppDbcontext>(), isProd);
            }
        }

        private static void SeedData(AppDbcontext context, bool isProd)
        {
            if(isProd)
            {
                Console.WriteLine("--> Attempting to Apply Migrations");
                try
                {
                    context.Database.Migrate();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"--> Could Not run Migrations: {ex.Message}");
                }
            }

            if(!context.Platforms.Any())
            {
                Console.WriteLine("Seeding Data..");

                context.Platforms.AddRange(
                    new Platform { Name = "Dot Net", Cost = "Free", Publisher = "Microsoft" },
                    new Platform { Name = "SQL Server", Cost = "Free", Publisher = "Microsoft" },
                    new Platform { Name = "Kubernetes", Cost = "Free", Publisher = "Cloud Native Computing Foundation" }
                    );

                context.SaveChanges();
            }
            else
            {
                Console.WriteLine("We already have data");
            }
        }
    }
}
