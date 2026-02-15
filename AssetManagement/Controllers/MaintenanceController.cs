using AssetManagement.Data;
using AssetManagement.DTOs;
using AssetManagement.Models.Entities;
using AssetManagement.Models.Enums;
using AssetManagement.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssetManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Manager")] // ONLY manager can access maintenance
    public class MaintenanceController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly IMaintenanceService _maintenanceService;

        public MaintenanceController(ApplicationDbContext db, IMaintenanceService maintenanceService)
        {
            _db = db;
            _maintenanceService = maintenanceService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _db.Maintenances
                .Include(a => a.Asset)
                .Where(a => a.Status != MaintenanceStatus.Cancelled)
                .Select(a => new MaintenanceResponseDto(
                    a.MaintenanceID,
                    a.AssetID,
                    a.Asset != null ? a.Asset.Name : string.Empty,
                    a.Description,
                    a.ScheduleDate,
                    a.CompletedDate,
                    a.Status
                ))
                .ToListAsync();

            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Create(MaintenanceCreateDto dto)
        {
            var m = new Maintenance
            {
                AssetID = dto.AssetID,
                Description = dto.Description,
                ScheduleDate = dto.ScheduleDate,
                Status = MaintenanceStatus.Scheduled,
                CreatedAt = DateTime.UtcNow
            };

            _db.Set<Maintenance>().Add(m);
            await _db.SaveChangesAsync();

            return Created("", new { message = "Maintenance scheduled" });
        }

        [HttpPost("complete/{id}")]
        public async Task<IActionResult> Complete(int id, [FromBody] DateTime completedDate)
        {
            await _maintenanceService.CompleteMaintenanceAsync(id, completedDate);
            return Ok(new { message = "Maintenance completed" });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, MaintenanceUpdateDto dto)
        {
            var m = await _db.Set<Maintenance>().FindAsync(id);
            if (m == null) return NotFound();

            m.Description = dto.Description;
            m.ScheduleDate = dto.ScheduleDate;
            m.CompletedDate = dto.CompletedDate;
            m.Status = dto.Status;
            m.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var m = await _db.Set<Maintenance>().FindAsync(id);
            if (m == null) return NotFound();

            m.Status = MaintenanceStatus.Cancelled;
            m.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
