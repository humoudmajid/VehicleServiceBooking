using Microsoft.EntityFrameworkCore;
using VehicleServiceBooking.Data.DbContexts;
using VehicleServiceBooking.Data.Models;

namespace VehicleServiceBooking.Data.Repositories;

public class ServiceTypeRepository
{
    private readonly DataContext _context;

    public ServiceTypeRepository(DataContext context)
    {
        _context = context;
    }

    public async Task<List<ServiceType>> GetAllAsync()
    {
        return await _context.ServiceTypes.ToListAsync();
    }

    public async Task<ServiceType?> GetByIdAsync(int id)
    {
        return await _context.ServiceTypes
            .FirstOrDefaultAsync(s => s.Id == id);
    }
}