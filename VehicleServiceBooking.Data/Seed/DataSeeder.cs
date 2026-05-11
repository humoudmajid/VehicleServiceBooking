using VehicleServiceBooking.Data.DbContexts;
using VehicleServiceBooking.Data.Models;

namespace VehicleServiceBooking.Data.Seed;

public static class DataSeeder
{
    public static async Task SeedAsync(DataContext context)
    {
        if (!context.ServiceTypes.Any())
        {
            context.ServiceTypes.AddRange(
                new ServiceType { Name = "Oil Change", Description = "Standard oil and filter change", Duration = 60 },
                new ServiceType { Name = "MOT Test", Description = "Annual MOT inspection", Duration = 90 },
                new ServiceType { Name = "Tyre Replacement", Description = "Single tyre replacement", Duration = 45 },
                new ServiceType { Name = "Full Service", Description = "Comprehensive vehicle service", Duration = 120 }
            );
        }

        await context.SaveChangesAsync();
    }
}