using Microsoft.EntityFrameworkCore;
using VehicleServiceBooking.Data.Models;

namespace VehicleServiceBooking.Data.DbContexts;

public class DataContext : DbContext
{
    public DataContext()
    {
    }

    public DataContext(DbContextOptions opt) : base(opt)
    {
    }

    public DbSet<ServiceType> ServiceTypes { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
}