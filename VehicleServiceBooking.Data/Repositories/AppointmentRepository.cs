using Microsoft.EntityFrameworkCore;
using VehicleServiceBooking.Data.DbContexts;
using VehicleServiceBooking.Data.Models;

namespace VehicleServiceBooking.Data.Repositories;

public interface IAppointmentRepository
{
    Task<List<Appointment>> GetAllAsync(int page, int pageSize);
    Task<Appointment?> GetByIdAsync(int id);
    Task<bool> IsSlotTakenAsync(int serviceTypeId, DateTime scheduledDateTime);
    Task<Appointment> CreateAsync(Appointment appointment);
    Task<Appointment> UpdateAsync(Appointment appointment);
    Task<bool> DeleteAsync(int id);
}

public class AppointmentRepository : IAppointmentRepository
{
    
    private readonly DataContext _context;

    public AppointmentRepository(DataContext context)
    {
        _context = context;
    }

    public async Task<List<Appointment>> GetAllAsync(int page, int pageSize)
    {
        return await _context.Appointments
            .Include(a => a.ServiceType)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<Appointment?> GetByIdAsync(int id)
    {
        return await _context.Appointments
            .Include(a => a.ServiceType)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<bool> IsSlotTakenAsync(int serviceTypeId, DateTime scheduledDateTime)
    {
        return await _context.Appointments
            .AnyAsync(a => a.ServiceTypeId == serviceTypeId 
                && a.ScheduledDate == scheduledDateTime);
    }

public async Task<Appointment> CreateAsync(Appointment appointment)
{
    _context.Appointments.Add(appointment);
    await _context.SaveChangesAsync();
    
    // Reload with ServiceType included
    return await GetByIdAsync(appointment.Id) ?? appointment;
}

    public async Task<Appointment> UpdateAsync(Appointment appointment)
    {
        _context.Appointments.Update(appointment);
        await _context.SaveChangesAsync();
        return appointment;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var appointment = await GetByIdAsync(id);
        if (appointment == null) return false;
        
        _context.Appointments.Remove(appointment);
        await _context.SaveChangesAsync();
        return true;
    }
}