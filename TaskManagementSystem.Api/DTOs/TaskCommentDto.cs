namespace TaskManagementSystem.Api.DTOs
{
    public class TaskCommentCreateDto 
    {
        public string Content { get; set; } = string.Empty;
     
    }
    public class TaskCommentResponseDto
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string UserName { get; set; } = string.Empty;
        
    }
}
