using System.ComponentModel.DataAnnotations;
namespace TaskManagementSystem.Api.DTOs
{
    public class TeamCreateDtos
    {
        [Required]
        public string TeamName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class AssignUserToTeamDto
    {
        [Required]
        public int UserId { get; set; }
        [Required]
        public int TeamId { get; set; }
    }
}
