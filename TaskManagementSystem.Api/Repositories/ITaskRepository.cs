using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Api.Models;
namespace TaskManagementSystem.Api.Repositories
{
    public interface ITaskRepository
    {
        Task<IEnumerable<TaskItem>> GetAllAsync(string? status = null, string? priority = null, DateTime? deadlineBefore = null);
        Task<TaskItem> GetByIdAsync(int id);
        Task AddAsync(TaskItem taskItem);
        void Update(TaskItem taskItem);
        void Delete(TaskItem taskItem);
        Task SaveChangesAsync();
        
    }
}
