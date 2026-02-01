using TaskEntity = TaskManagement.Models.Task;
using TaskManagement.DataContext;

namespace TaskManagement.Repositories
{
    public class TaskRepository : Repository<TaskEntity>, ITaskRepository
    {
        public TaskRepository(TaskDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<TaskEntity>> GetCompletedTasksAsync()
        {
            return await FindAsync(t => t.IsCompleted);
        }
    }
}
