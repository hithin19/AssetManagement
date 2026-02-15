using AssetManagement.DTOs;
using AssetManagement.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace AssetManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AssignmentsController : ControllerBase
    {
        private readonly IAssignmentService _assignmentService;

        private readonly AssetManagement.Data.ApplicationDbContext _db;

        public AssignmentsController(IAssignmentService assignmentService, AssetManagement.Data.ApplicationDbContext db)
        {
            _assignmentService = assignmentService;
            _db = db;
        }
        [HttpGet]
        public async  Task<IActionResult> GetAll()
        {
            var a = await _db.Assignments
                .Include(a=> a.Asset)
                .Include(a=> a.AssignedToUser)
                .Select(a=> new AssignmentResponseDto(
                    a.AssignmentID,
                    a.AssetID,
                    a.Asset != null ? a.Asset.Name : string.Empty,
                    a.AssignedToUserID,
                    a.AssignedToUser != null ? a.AssignedToUser.Name : string.Empty,
                    a.AssignedDate,
                    a.ReturnDate,
                    a.Status,
                    a.Location
                )).ToListAsync();

            return Ok(a);
        }

        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Manager")]
        [HttpPost("assign")]
        public async Task<IActionResult> Assign(AssignAssetDto dto)
        {
            // prefer implemented service
            await _assignmentService.AssignAssetAsync(dto.AssetID, dto.AssignedToUserID, dto.AssignedDate, dto.Location ?? string.Empty);
            return Ok();
        }

        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Manager")]
        [HttpPost("return")]
        public async Task<IActionResult> Return(ReturnAssetDto dto)
        {
            await _assignmentService.ReturnAssetAsync(dto.AssignmentID, dto.ReturnDate);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, AssignmentResponseDto dto)
        {
            var a = await _db.Set<AssetManagement.Models.Entities.Assignment>().FindAsync(id);
            if (a == null) return NotFound();

            a.ReturnDate = dto.ReturnDate;
            a.Status = dto.Status;
            a.Location = dto.Location;
            a.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return NoContent();
        }

    }
}
