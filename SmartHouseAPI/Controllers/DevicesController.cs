using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHouseApi.Data;
using SmartHouseApi.DTOs;
using SmartHouseApi.Models;

namespace SmartHouseApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DevicesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DevicesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetDevices([FromQuery] int roomId)
        {
            var devices = await _context.Devices
                .Where(d => d.RoomId == roomId)
                .ToListAsync();

            return Ok(devices);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDevice(int id)
        {
            var device = await _context.Devices.FindAsync(id);
            if (device == null)
                return NotFound(new { message = "Устройство не найдено" });

            return Ok(device);
        }

        [HttpPost]
        public async Task<IActionResult> CreateDevice([FromBody] Device device)
        {
            if (string.IsNullOrWhiteSpace(device.Name))
                return BadRequest(new { message = "Название устройства обязательно" });

            if (string.IsNullOrWhiteSpace(device.Identifier))
                return BadRequest(new { message = "Идентификатор устройства обязателен" });

            device.UpdatedAt = DateTime.UtcNow;
            _context.Devices.Add(device);
            await _context.SaveChangesAsync();

            return Ok(device);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDevice(int id, [FromBody] DeviceUpdateRequest request)
        {
            var device = await _context.Devices.FindAsync(id);
            if (device == null)
                return NotFound(new { message = "Устройство не найдено" });

            device.IsOn = request.IsOn;
            device.Value1 = request.Value1;
            device.Value2 = request.Value2;
            device.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(device);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDevice(int id)
        {
            var device = await _context.Devices.FindAsync(id);
            if (device == null)
                return NotFound(new { message = "Устройство не найдено" });

            _context.Devices.Remove(device);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Устройство удалено" });
        }
    }
}
