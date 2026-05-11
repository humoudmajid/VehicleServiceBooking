using AutoMapper;
using Moq;
using NUnit.Framework;
using VehicleServiceBooking.Application;
using VehicleServiceBooking.Application.DTOs;
using VehicleServiceBooking.Application.Services;
using VehicleServiceBooking.Data.Models;
using VehicleServiceBooking.Data.Repositories;

namespace VehicleServiceBooking.Tests;

public class Tests
{
    private Mock<IAppointmentRepository> _mockRepo;
    private IMapper _mapper;
    private AppointmentService _service;

    [SetUp]
    public void Setup()
    {
        _mockRepo = new Mock<IAppointmentRepository>();

        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>(), 
            Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);
        _mapper = config.CreateMapper();

        _service = new AppointmentService(_mockRepo.Object, _mapper);
    }

    private CreateAppointmentRequest ValidRequest() => new CreateAppointmentRequest
    {
        CustomerName = "John Smith",
        Email = "john@email.com",
        Phone = "07700900000",
        VehicleVIN = "1HGBH41JXMN109186",
        ServiceTypeId = 1,
        ScheduledDate = new DateTime(2026, 5, 11, 9, 0, 0)
    };

    [Test]
    public async Task CreateAsync_ShouldThrow_WhenVINIsNot17Characters()
    {
        var request = ValidRequest();
        request.VehicleVIN = "SHORT";

        var ex = Assert.ThrowsAsync<ArgumentException>(() => _service.CreateAsync(request));
        Assert.That(ex.Message, Does.Contain("17 characters"));
    }

    [Test]
    public async Task CreateAsync_ShouldThrow_WhenSlotIsOutsideBusinessHours()
    {
        var request = ValidRequest();
        request.ScheduledDate = new DateTime(2026, 5, 11, 19, 0, 0);

        var ex = Assert.ThrowsAsync<ArgumentException>(() => _service.CreateAsync(request));
        Assert.That(ex.Message, Does.Contain("08:00"));
    }

    [Test]
    public async Task CreateAsync_ShouldThrow_WhenSlotIsOnAWeekend()
    {
        var request = ValidRequest();
        request.ScheduledDate = new DateTime(2026, 5, 9, 9, 0, 0);

        var ex = Assert.ThrowsAsync<ArgumentException>(() => _service.CreateAsync(request));
        Assert.That(ex.Message, Does.Contain("Monday"));
    }

    [Test]
    public async Task CreateAsync_ShouldThrow_WhenSlotIsAlreadyTaken()
    {
        var request = ValidRequest();

        _mockRepo.Setup(r => r.IsSlotTakenAsync(request.ServiceTypeId, request.ScheduledDate))
                 .ReturnsAsync(true);

        var ex = Assert.ThrowsAsync<InvalidOperationException>(() => _service.CreateAsync(request));
        Assert.That(ex.Message, Does.Contain("already booked"));
    }

    [Test]
    public async Task CreateAsync_ShouldReturnAppointmentDto_WhenRequestIsValid()
    {
        var request = ValidRequest();

        _mockRepo.Setup(r => r.IsSlotTakenAsync(request.ServiceTypeId, request.ScheduledDate))
                 .ReturnsAsync(false);

        _mockRepo.Setup(r => r.CreateAsync(It.IsAny<Appointment>()))
                 .ReturnsAsync(new Appointment
                 {
                     Id = 1,
                     CustomerName = request.CustomerName,
                     Email = request.Email,
                     Phone = request.Phone,
                     VehicleVIN = request.VehicleVIN,
                     ServiceTypeId = request.ServiceTypeId,
                     ScheduledDate = request.ScheduledDate
                 });

        var result = await _service.CreateAsync(request);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.CustomerName, Is.EqualTo("John Smith"));
        Assert.That(result.VehicleVIN, Is.EqualTo("1HGBH41JXMN109186"));
    }

    [Test]
    public async Task CancelAsync_ShouldReturnFalse_WhenAppointmentDoesNotExist()
    {
        _mockRepo.Setup(r => r.DeleteAsync(999))
                 .ReturnsAsync(false);

        var result = await _service.CancelAsync(999);
        Assert.That(result, Is.False);
    }

    [Test]
    public async Task CancelAsync_ShouldReturnTrue_WhenAppointmentExists()
    {
        _mockRepo.Setup(r => r.DeleteAsync(1))
                 .ReturnsAsync(true);

        var result = await _service.CancelAsync(1);
        Assert.That(result, Is.True);
    }
}