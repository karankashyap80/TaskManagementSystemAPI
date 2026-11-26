namespace TaskManagementSystem.Api.DTOs
{
    public class TaskCreateDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Priority { get; set; } = "Medium";
        public DateTime? Deadline { get; set; }
        public int AssignedToUserId { get; set; }
    }
}
