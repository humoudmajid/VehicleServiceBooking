namespace VehicleServiceBooking.Application.DTOs;

public class UpdateAppointmentRequest
{
    public string CustomerName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string VehicleVIN { get; set; } = string.Empty;
    public int ServiceTypeId { get; set; }
    public DateTime ScheduledDate { get; set; }
}