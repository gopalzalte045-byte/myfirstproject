using Microsoft.AspNetCore.Mvc;
using TaskManagement.Services;
using TaskEntity = TaskManagement.Models.Task;

namespace TaskManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        // GET: api/task
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _taskService.GetAllTasksAsync());
        }

        // GET: api/task/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var task = await _taskService.GetTaskByIdAsync(id);
            if (task == null)
                return NotFound();

            return Ok(task);
        }

        // POST: api/task
        [HttpPost]
        public async Task<IActionResult> Create(TaskEntity task)
        {
            await _taskService.CreateTaskAsync(task);
            return Ok(task);
        }

        // PUT: api/task/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, TaskEntity task)
        {
            task.Id = id;                 // URL se id set
            await _taskService.UpdateTaskAsync(task);
            return NoContent();           // 204
        }



        // DELETE: api/task/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _taskService.DeleteTaskAsync(id);
            return NoContent();
        }

        // GET: api/task/completed
        [HttpGet("completed")]
        public async Task<IActionResult> Completed()
        {
            return Ok(await _taskService.GetCompletedTasksAsync());
        }
    }
}
