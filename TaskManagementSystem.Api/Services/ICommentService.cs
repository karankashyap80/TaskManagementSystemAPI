using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Api.DTOs;
namespace TaskManagementSystem.Api.Services
{
    public interface ICommentService
    {
        Task<TaskCommentResponseDto> AddCommentAsync(int taskId, int userId, string content);
        Task<IEnumerable<TaskCommentResponseDto>> GetCommentsByTaskAsync(int taskId);
    }
}
