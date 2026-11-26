using TaskManagementSystem.Api.DTOs;
using TaskManagementSystem.Api.Models;
namespace TaskManagementSystem.Api.Services
{
    public interface ITaskService
    {
        Task<TaskItem> CreateTaskAsnyc(TaskCreateDto model, int creatorId);
        Task<IEnumerable<TaskResponseDto>> GetAllTasksAsync(string? status = null, string? priority = null, DateTime? deadlineBefore = null);
        Task<bool> UpdateTaskAsync(int id, TaskUpdateDto model);
        Task<bool> DeleteTaskAsync(int id);
    }
}
