namespace VehicleServiceBooking.Application.DTOs;

public class AppointmentDto
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string VehicleVIN { get; set; } = string.Empty;
    public DateTime ScheduledDate { get; set; }
    public ServiceTypeDto ServiceType { get; set; } = null!;
}