using VehicleServiceBooking.Application.Services;

namespace VehicleServiceBooking.Api.Endpoints;

public static class ServiceTypeEndpoints
{
    public static void AddServiceTypeEndpoints(this WebApplication app)
    {
        app.MapGet("/api/service-types", async (ServiceTypeService service) =>
        {
            try
            {
                var serviceTypes = await service.GetAllAsync();
                return Results.Ok(serviceTypes);
            }
            catch (Exception ex)
            {
                return Results.Problem(ex.Message);
            }
        });

        app.MapGet("/api/service-types/{id}", async (int id, ServiceTypeService service) =>
        {
            try
            {
                var serviceType = await service.GetByIdAsync(id);
                if (serviceType == null)
                    return Results.NotFound($"Service type with ID {id} not found.");
                return Results.Ok(serviceType);
            }
            catch (Exception ex)
            {
                return Results.Problem(ex.Message);
            }
        });
    }
}