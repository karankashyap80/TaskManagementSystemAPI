using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Api.Data;
using TaskManagementSystem.Api.DTOs;
using TaskManagementSystem.Api.Models;

namespace TaskManagementSystem.Api.Services
{
    public class CommentService : ICommentService
    {
        private readonly ApplicationDbContext _context;
        public CommentService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<TaskCommentResponseDto> AddCommentAsync(int taskId, int userId, string comment)
        {
            var Comment = new Comment
            {
                TaskId = taskId,
                UserId = userId,
                Content = comment,
                CreatedAt = DateTime.UtcNow
            };

            _context.Comments.Add(Comment);
            await _context.SaveChangesAsync();
            var user = await _context.Users.FindAsync(userId);

            return new TaskCommentResponseDto
            {
                Id = Comment.Id,
                Content = Comment.Content,
                CreatedAt = Comment.CreatedAt,
                UserName = user?.UserName ?? "Unknown"
            };

        }

        public Task<IEnumerable<TaskCommentResponseDto>> GetCommentsByTaskAsync(int taskId)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<TaskCommentResponseDto>> GetCommentsByTaskIdAsync(int taskId)
        {
            return await _context.Comments
                .Where(c => c.TaskId == taskId)
                .Include(c => c.User)
                .Select(c => new TaskCommentResponseDto
                {
                    Id = c.Id,
                    Content = c.Content,
                    CreatedAt = c.CreatedAt,
                    UserName = c.User != null ? c.User.UserName : "Unknown"
                })
                .ToListAsync();
        }
    }
}