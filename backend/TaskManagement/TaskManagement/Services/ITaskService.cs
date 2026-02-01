using TaskEntity = TaskManagement.Models.Task;

namespace TaskManagement.Services
{
    public interface ITaskService
    {
        Task<TaskEntity> GetTaskByIdAsync(int id);
        Task<IEnumerable<TaskEntity>> GetAllTasksAsync();
        Task<IEnumerable<TaskEntity>> GetCompletedTasksAsync();
        Task CreateTaskAsync(TaskEntity task);
        Task UpdateTaskAsync(TaskEntity task);
        Task DeleteTaskAsync(int id);
    }
}
