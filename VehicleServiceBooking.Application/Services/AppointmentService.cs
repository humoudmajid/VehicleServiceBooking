using AutoMapper;
using VehicleServiceBooking.Application.DTOs;
using VehicleServiceBooking.Data.Models;
using VehicleServiceBooking.Data.Repositories;

namespace VehicleServiceBooking.Application.Services;

public class AppointmentService
{
    private readonly IAppointmentRepository _repository;
    private readonly IMapper _mapper;

    public AppointmentService(IAppointmentRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<AppointmentDto> CreateAsync(CreateAppointmentRequest request)
    {
        ValidateAppointment(request.VehicleVIN, request.ScheduledDate, request.ServiceTypeId);

        var slotTaken = await _repository.IsSlotTakenAsync(request.ServiceTypeId, request.ScheduledDate);
        if (slotTaken)
            throw new InvalidOperationException("This time slot is already booked for the selected service type.");

        var appointment = new Appointment
        {
            CustomerName = request.CustomerName,
            Email = request.Email,
            Phone = request.Phone,
            VehicleVIN = request.VehicleVIN,
            ServiceTypeId = request.ServiceTypeId,
            ScheduledDate = request.ScheduledDate
        };

        var created = await _repository.CreateAsync(appointment);
        return _mapper.Map<AppointmentDto>(created);
    }

    public async Task<AppointmentDto> UpdateAsync(int id, UpdateAppointmentRequest request)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null)
            throw new KeyNotFoundException($"Appointment with ID {id} not found.");

        ValidateAppointment(request.VehicleVIN, request.ScheduledDate, request.ServiceTypeId);

        var slotTaken = await _repository.IsSlotTakenAsync(request.ServiceTypeId, request.ScheduledDate);
        if (slotTaken && existing.ScheduledDate != request.ScheduledDate)
            throw new InvalidOperationException("This time slot is already booked for the selected service type.");

        existing.CustomerName = request.CustomerName;
        existing.Email = request.Email;
        existing.Phone = request.Phone;
        existing.VehicleVIN = request.VehicleVIN;
        existing.ServiceTypeId = request.ServiceTypeId;
        existing.ScheduledDate = request.ScheduledDate;

        var updated = await _repository.UpdateAsync(existing);
        return _mapper.Map<AppointmentDto>(updated);
    }

    public async Task<bool> CancelAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }

    // Private validation — all business rules in one place
    private void ValidateAppointment(string vin, DateTime scheduledDate, int serviceTypeId)
    {
        // Rule 1 — VIN must be exactly 17 characters
        if (vin.Length != 17)
            throw new ArgumentException("Vehicle VIN must be exactly 17 characters.");

        // Rule 2 — Must be Monday to Friday
        if (scheduledDate.DayOfWeek == DayOfWeek.Saturday || 
            scheduledDate.DayOfWeek == DayOfWeek.Sunday)
            throw new ArgumentException("Appointments can only be scheduled Monday to Friday.");

        // Rule 3 — Must be within business hours 08:00 to 17:00
        if (scheduledDate.Hour < 8 || scheduledDate.Hour >= 17)
            throw new ArgumentException("Appointments must be scheduled between 08:00 and 17:00.");

        // Rule 4 — Must be on an exact hour
        if (scheduledDate.Minute != 0 || scheduledDate.Second != 0)
            throw new ArgumentException("Appointments must be booked on the hour (e.g. 09:00, not 09:30).");
    }
}