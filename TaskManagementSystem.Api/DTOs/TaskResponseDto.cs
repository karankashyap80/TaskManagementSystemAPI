using Octokit;

namespace TaskManagementSystem.Api.DTOs
{
    public class AssignedUserSummaryDto
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public int? TeamId { get; set; }
    }

    public class TaskResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = "To Do";
        public string Priority { get; set; } = "Medium";
        public DateTime? Deadline { get; set; }
      
        public int? AssignedToUserId { get; set; }

        public AssignedUserSummaryDto? AssignedToUser { get; set; }  
        public int CreateByUserId { get; set; }

    }

}
