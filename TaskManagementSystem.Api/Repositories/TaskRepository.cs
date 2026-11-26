using TaskManagementSystem.Api.Models;
using TaskManagementSystem.Api.Data;
using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Api.Repositories;
using TaskManagementSystem.Api.Services;

namespace TaskManagementSystem.Api.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly ApplicationDbContext _context;
        
        public TaskRepository(ApplicationDbContext context)
        {
            _context = context;
           
        }

        public async Task<IEnumerable<TaskItem>> GetAllAsync(string? status = null, string? priority = null, DateTime? deadlineBefore = null)

        {
            var query = _context.TaskItems.Include(t => t.AssignedToUser).AsQueryable();

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(t => t.Status.ToLower() == status. Trim(). ToLower());
            }

            if (!string.IsNullOrEmpty(priority))
            {
                query = query.Where(t => t.Priority.ToLower() == priority.Trim().ToLower());
            }

            if (deadlineBefore.HasValue)
            {
                query = query.Where(t => t.Deadline <= deadlineBefore.Value);
            }

            return await query.ToListAsync();
        }

        public async Task<TaskItem> GetByIdAsync(int id)
        {
            return await _context.TaskItems.Include(t => t.AssignedToUser).FirstOrDefaultAsync(t => t.Id == id);
        }
        public async Task AddAsync(TaskItem taskItem)
        {
            await _context.TaskItems.AddAsync(taskItem);
        }

        public void Update(TaskItem taskItem)
        {
            _context.TaskItems.Update(taskItem);
        }
        public void Delete(TaskItem taskItem)
        {
            _context.TaskItems.Remove(taskItem);
        }
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

    }
}
