using TaskManagementSystem.Api.Services;
using Microsoft.Extensions.Logging;
using TaskManagementSystem.Api.Repositories;
namespace TaskManagementSystem.Api.Services
{
    public class NotificationService : INotificationService
    {
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(ILogger<NotificationService> logger)
        {
            _logger = logger;
            
        }

        public async Task SendTaskAssignedNotificationAsync(int TaskId, string taskTitle, int? assignedToUserId)
        {
            // Implementation for sending task assigned notification
            var targetUser = assignedToUserId.HasValue ? $"User ID: {assignedToUserId.Value}" : "Unassigned";

            _logger.LogInformation(
                "[MOCK NOTIFICATION] Task Assigned -> TaskId: {TaskId}, Title:{TaskTitle}, TargetUser: {TargetUser}",
                TaskId,
                taskTitle,
                targetUser);

            //return Task.CompletedTask
        }

        public async Task SendTaskStatusUpdatedNotificationAsync(int TaskId, string taskTitle, string oldStatus, string newStatus)
        {
            if (_logger.IsEnabled(LogLevel.Information))
            {
                // Implementation for sending task status updated notification
                _logger.LogInformation(
                    "[MOCK NOTIFICATION] Task Status Updated -> TaskId: {TaskId}, TaskTitle: {TaskTitle}, OldStatus: {OldStatus}, NewStatus: {NewStatus}",
                    TaskId,
                    taskTitle,
                    oldStatus,
                    newStatus);

                //return Task.CompletedTask;
            }
        }


    }
}
    

