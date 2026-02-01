using TaskEntity = TaskManagement.Models.Task;
using TaskManagement.Repositories;

namespace TaskManagement.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;

        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<TaskEntity> GetTaskByIdAsync(int id)
        {
            return await _taskRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<TaskEntity>> GetAllTasksAsync()
        {
            return await _taskRepository.GetAllAsync();
        }

        public async Task<IEnumerable<TaskEntity>> GetCompletedTasksAsync()
        {
            return await _taskRepository.GetCompletedTasksAsync();
        }

        public async Task CreateTaskAsync(TaskEntity task)
        {
            if (string.IsNullOrWhiteSpace(task.Title))
                throw new ArgumentException("Task title is required");

            task.CreatedDate = DateTime.UtcNow;
            await _taskRepository.AddAsync(task);
        }

        public async Task UpdateTaskAsync(TaskEntity task)
        {
            // 1️⃣ DB se existing record lao
            var existingTask = await _taskRepository.GetByIdAsync(task.Id);

            if (existingTask == null)
                throw new Exception("Task not found");

            // 2️⃣ Sirf allowed fields update karo
            existingTask.Title = task.Title;
            existingTask.Description = task.Description;
            existingTask.IsCompleted = task.IsCompleted;

            // ❌ CreatedDate ko change nahi karna (PDF logic)

            // 3️⃣ Repository ko safe entity bhejo
            await _taskRepository.UpdateAsync(existingTask);
        }


        public async Task DeleteTaskAsync(int id)
        {
            await _taskRepository.DeleteAsync(id);
        }
    }
}
