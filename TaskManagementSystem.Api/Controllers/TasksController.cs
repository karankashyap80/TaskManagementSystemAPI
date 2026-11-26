using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskManagementSystem.Api.Models;
using Microsoft.AspNetCore.Http;
using TaskManagementSystem.Api.Services;
using TaskManagementSystem.Api.DTOs;


namespace TaskManagementSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;
        private readonly ICommentService _commentService;

        public TasksController(ITaskService taskService, ICommentService commentService)
        {
            _taskService = taskService;
            _commentService = commentService;
        }
        [Authorize(Roles = "Admin,Manager")]
        [HttpPost]
        public async Task<IActionResult> CreateTask([FromBody] TaskCreateDto model)
        {
            var creatorIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(creatorIdStr, out var creatorId))
            {
                return Unauthorized(new { Message = "Invalid creator ID." });
            }
            var createdTask = await _taskService.CreateTaskAsnyc(model, creatorId);
            return Ok(new{ message  = "Task created and assigned successfully.", task = createdTask.Id });
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetTasks([FromQuery] string? status, [FromQuery] string? priority, [FromQuery] DateTime? deadlineBefore)
        {
            var tasks = await _taskService.GetAllTasksAsync(status, priority, deadlineBefore);
            return Ok(tasks);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, [FromBody] TaskUpdateDto model)
        {
            var result = await _taskService.UpdateTaskAsync(id, model);
            if(!result)
            {
                return NotFound(new { message = "Task not found." });
            }   
            return Ok(new {message = "Task updated successfully."});
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var result = await _taskService.DeleteTaskAsync(id);
            if(!result)
            {
                return NotFound(new { message = "Task not found." });
            }
            return Ok(new {message = "Task deleted successfully."});
        }

        [Authorize]
        [HttpPost("{taskId}/comments")]
        public async Task<IActionResult> AddComment(int taskId, [FromBody] TaskCommentCreateDto dto)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null) return Unauthorized();
            
            int userId = int.Parse(userIdClaim);

            
            var comment = await _commentService.AddCommentAsync(taskId, userId, dto.Content);
            return Ok(comment);

        }

        [Authorize]
        [HttpGet("{taskId}/comments")]
        public async Task<IActionResult> GetComments(int taskId)
        {
            var comment = await _commentService.GetCommentsByTaskAsync(taskId);
            return Ok(comment);
        }
    }
}
