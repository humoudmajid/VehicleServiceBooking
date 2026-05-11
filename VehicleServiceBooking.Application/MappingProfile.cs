using AutoMapper;
using VehicleServiceBooking.Application.DTOs;
using VehicleServiceBooking.Data.Models;

namespace VehicleServiceBooking.Application;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<ServiceType, ServiceTypeDto>();
        CreateMap<Appointment, AppointmentDto>();
    }
}