namespace TaskManagementSystem.Api.Services
{
    public interface INotificationService
    {
        Task SendTaskAssignedNotificationAsync(int TaskId, string taskTitle, int? assignedToUserId);
        Task SendTaskStatusUpdatedNotificationAsync(int TaskId, string taskTitle, string oldStatus, string newStatus);
    }
}
