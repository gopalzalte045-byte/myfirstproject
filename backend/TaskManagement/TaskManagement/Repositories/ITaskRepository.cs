using TaskEntity = TaskManagement.Models.Task;

namespace TaskManagement.Repositories
{
    public interface ITaskRepository : IRepository<TaskEntity>
    {
        Task<IEnumerable<TaskEntity>> GetCompletedTasksAsync();
    }
}
