using Microsoft.AspNetCore.Mvc;
using IoTPlatform.Application.Interfaces;
using IoTPlatform.Domain.Entities;

namespace IoTPlatform.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DeviceAssetsController : ControllerBase
{
    private readonly IDeviceAssetRepository _repository;

    public DeviceAssetsController(IDeviceAssetRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DeviceAsset>>> GetAll()
    {
        var devices = await _repository.GetAllAsync();
        return Ok(devices);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DeviceAsset>> GetById(Guid id)
    {
        var device = await _repository.GetByIdAsync(id);

        if (device == null)
        {
            return NotFound();
        }

        return Ok(device);
    }
}
