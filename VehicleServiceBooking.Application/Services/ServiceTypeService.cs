using AutoMapper;
using VehicleServiceBooking.Application.DTOs;
using VehicleServiceBooking.Data.Repositories;

namespace VehicleServiceBooking.Application.Services;

public class ServiceTypeService
{
    private readonly ServiceTypeRepository _repository;
    private readonly IMapper _mapper;

    public ServiceTypeService(ServiceTypeRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<ServiceTypeDto>> GetAllAsync()
    {
        var serviceTypes = await _repository.GetAllAsync();
        return _mapper.Map<List<ServiceTypeDto>>(serviceTypes);
    }

    public async Task<ServiceTypeDto?> GetByIdAsync(int id)
    {
        var serviceType = await _repository.GetByIdAsync(id);
        if (serviceType == null) return null;
        return _mapper.Map<ServiceTypeDto>(serviceType);
    }
}