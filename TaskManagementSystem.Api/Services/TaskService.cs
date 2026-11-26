using Microsoft.Identity.Client;
using TaskManagementSystem.Api.DTOs;
using TaskManagementSystem.Api.Models;
using TaskManagementSystem.Api.Repositories;
namespace TaskManagementSystem.Api.Services;

public class TaskService : ITaskService
{
    private readonly INotificationService _notificationService;
    private readonly ITaskRepository _taskRepository;
    public TaskService(ITaskRepository taskRepository, INotificationService notificationService)
    {
        _taskRepository = taskRepository;
        _notificationService = notificationService;
    }
    public async Task<TaskItem> CreateTaskAsnyc(TaskCreateDto model, int creatorId)
    {
        var taskItem = new TaskItem
        {
            Title = model.Title,
            Description = model.Description,
            Priority = model.Priority,
            Deadline = model.Deadline,
            AssignedToUserId = model.AssignedToUserId,
            CreateByUserId = creatorId,
            Status = "To Do",
        };

        await _taskRepository.AddAsync(taskItem);
        await _taskRepository.SaveChangesAsync();
        await _notificationService.SendTaskAssignedNotificationAsync(taskItem.Id, taskItem.Title, taskItem.AssignedToUserId);
        return taskItem;
    }
    public async Task<IEnumerable<TaskResponseDto>> GetAllTasksAsync(
        string? status = null, 
        string? priority = null,
        DateTime? deadlineBefore = null)
    {
        var tasks = await _taskRepository.GetAllAsync(status, priority, deadlineBefore);
        return tasks.Select(t => new TaskResponseDto
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            Status = t.Status,
            Priority = t.Priority,
            Deadline = t.Deadline,
            AssignedToUserId = t.AssignedToUserId,
            CreateByUserId = t.CreateByUserId,
            AssignedToUser = t.AssignedToUser != null ? new AssignedUserSummaryDto
            {
                Id = t.AssignedToUser.Id,
                UserName = t.AssignedToUser.UserName,
                Email = t.AssignedToUser.Email,
                Role = t.AssignedToUser.Role,
                TeamId = t.AssignedToUser.TeamId
            } : null,

        });
    }

    public async Task<bool> UpdateTaskAsync(int id, TaskUpdateDto model)
    {
        var taskItem = await _taskRepository.GetByIdAsync(id);
        if (taskItem == null)
        {
            return false;
        }
        var oldStatus = taskItem.Status;
        var oldAssignedToUserId = taskItem.AssignedToUserId;

        taskItem.Title = model.Title;
        taskItem.Description = model.Description;
        taskItem.Priority = model.Priority;
        taskItem.Deadline = model.Deadline;
        taskItem.Status = model.Status;
        taskItem.AssignedToUserId = model.AssignedToUserId;

        _taskRepository.Update(taskItem);
        await _taskRepository.SaveChangesAsync();
        if (oldStatus != model.Status)
        {
            await _notificationService.SendTaskStatusUpdatedNotificationAsync(
                taskItem.Id,
                taskItem.Title, 
                oldStatus, 
                model.Status);
        }
        if (oldAssignedToUserId != model.AssignedToUserId && model.AssignedToUserId > 0)
        {
            await _notificationService.SendTaskAssignedNotificationAsync(
                taskItem.Id,
                taskItem.Title,
                model.AssignedToUserId);
        }

        return true;
    }
    public async Task<bool> DeleteTaskAsync(int id)
    {
        var taskItem = await _taskRepository.GetByIdAsync(id);
        if (taskItem == null)
        {
            return false;
        }

        _taskRepository.Delete(taskItem);
        await _taskRepository.SaveChangesAsync();
        return true;
    }

    
}
      