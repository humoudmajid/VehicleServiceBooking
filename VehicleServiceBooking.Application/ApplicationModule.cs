using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using VehicleServiceBooking.Application.Services;
using VehicleServiceBooking.Data.Repositories;
using AutoMapper;

namespace VehicleServiceBooking.Application;

public static class ApplicationModule
{
    public static void AddApplicationModule(IServiceCollection services, ConfigurationManager builderConfiguration)
    {
        // Register AutoMapper with our mapping profile
        services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

        // Register services
        services.AddScoped<ServiceTypeService>();
        services.AddScoped<AppointmentService>();
        services.AddScoped<IAppointmentRepository, AppointmentRepository>();
    }
}