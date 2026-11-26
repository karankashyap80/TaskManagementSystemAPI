using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Api.Data;
using TaskManagementSystem.Api.DTOs;
using TaskManagementSystem.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TaskManagementSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TeamsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public TeamsController(ApplicationDbContext context)
        {
            _context = context;
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateTeam(TeamCreateDtos Dto)
        {
            var team = new Team
            {
                TeamName = Dto.TeamName,
                Description = Dto.Description
            };

            _context.Teams.Add(team);
            await _context.SaveChangesAsync();

            return Ok(new
            { 
                    message = "Team created successfully.",
                    team.Id,
                    team.TeamName,
                    team.Description

            });
        }
        [HttpGet]
        public async Task<IActionResult> GetTeams()
        {
            var teams = await _context.Teams
                .Select(t => new
                {
                    t.Id,
                    t.TeamName,
                    t.Description,
                    Members = t.Users.Select(u => new
                    {
                        u.Id,
                        u.UserName,
                        u.Email,
                        u.Role
                    }).ToString()
                })
                .ToListAsync();
            return Ok(teams);
            
        }
        [Authorize(Roles = "Admin,Manager")]
        [HttpPost("assign-user")]
        public async Task<IActionResult> AssignUserToTeam([FromBody] AssignUserToTeamDto dto)
        {
            var team = await _context.Teams.FindAsync(dto.TeamId);
            if (team == null)
            
                return NotFound(new { message = "Team not found." });
            var user = await _context.Users.FindAsync(dto.UserId);
            if (user == null)
                return NotFound(new { message = "User not found." });

            user.TeamId = dto.TeamId;
            await _context.SaveChangesAsync();

            return Ok(new 
            {
                message = $"User '{user.UserName}' assigned to team '{team.TeamName}' successfully.",
                userId = user.Id,
                TeamId = team.Id
              
            });
        }

    }
}