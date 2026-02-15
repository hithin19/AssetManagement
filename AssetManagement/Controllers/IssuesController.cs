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
    [Authorize] // must be logged in
    public class IssuesController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly IIssueService _issueService;

        public IssuesController(ApplicationDbContext db, IIssueService issueService)
        {
            _db = db;
            _issueService = issueService;
        }

        // Employee + Manager can view
        [Authorize(Roles = "Employee,Manager")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var issues = await _db.Set<Issue>()
                .Include(i => i.Asset)
                .Include(i => i.ReportedBy)
                .Where(i => i.Status != IssueStatus.Closed)
                .Select(i => new IssueResponseDto(
                    i.IssueID,
                    i.AssetID,
                    i.Asset!.Name,
                    i.ReportedByUserID,
                    i.ReportedBy != null ? i.ReportedBy.Name : string.Empty,
                    i.Description,
                    i.ReportedDate,
                    i.Status
                ))
                .ToListAsync();

            return Ok(issues);
        }

        // Employee + Manager can create
        [Authorize(Roles = "Employee,Manager")]
        [HttpPost]
        public async Task<IActionResult> Create(IssueCreateDto dto)
        {
            await _issueService.LogIssueAsync(
                dto.AssetID,
                dto.ReportedByUserID,
                dto.Description ?? string.Empty,
                dto.RequiresRepair
            );

            return Created("", new { message = "Issue logged successfully" });
        }

        // Manager only
        [Authorize(Roles = "Manager")]
        [HttpPost("{id}/start")]
        public async Task<IActionResult> StartRepair(int id)
        {
            var issue = await _db.Set<Issue>().FindAsync(id);
            if (issue == null)
                return NotFound();

            if (issue.Status == IssueStatus.Closed)
                return BadRequest("Cannot start a closed issue");

            issue.Status = IssueStatus.InProgress;
            issue.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            return Ok(new { message = "Issue marked as InProgress" });
        }

        // Manager only
        [Authorize(Roles = "Manager")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, IssueUpdateDto dto)
        {
            var issue = await _db.Set<Issue>().FindAsync(id);
            if (issue == null) return NotFound();

            if (issue.Status == IssueStatus.Closed)
                return BadRequest("Closed issues cannot be modified");

            issue.Description = dto.Description;
            issue.Status = dto.Status;
            issue.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return NoContent();
        }

        // Manager only
        [Authorize(Roles = "Manager")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var issue = await _db.Set<Issue>().FindAsync(id);
            if (issue == null) return NotFound();

            issue.Status = IssueStatus.Closed;
            issue.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
