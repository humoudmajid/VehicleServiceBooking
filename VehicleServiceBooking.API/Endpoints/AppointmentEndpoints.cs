using VehicleServiceBooking.Application.DTOs;
using VehicleServiceBooking.Application.Services;

namespace VehicleServiceBooking.Api.Endpoints;

public static class AppointmentEndpoints
{
    public static void AddAppointmentEndpoints(this WebApplication app)
    {
        app.MapPost("/api/appointments", async (CreateAppointmentRequest request, AppointmentService service) =>
        {
            try
            {
                var appointment = await service.CreateAsync(request);
                return Results.Created($"/api/appointments/{appointment.Id}", appointment);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(ex.Message);
            }
        });

        app.MapPut("/api/appointments/{id}", async (int id, UpdateAppointmentRequest request, AppointmentService service) =>
        {
            try
            {
                var appointment = await service.UpdateAsync(id, request);
                return Results.Ok(appointment);
            }
            catch (KeyNotFoundException ex)
            {
                return Results.NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(ex.Message);
            }
        });
    }
}