using Microsoft.AspNetCore.Mvc;
using MyTasks.Application.DTOs;
using MyTasks.Application.Interfaces;

namespace MyTask.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var tasks = await _taskService.GetAllAsync();
            return Ok(tasks);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var task = await _taskService.GetByIdAsync(id);

            if (task == null)
                return NotFound();

            return Ok(task);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTaskDto dto)
        {
            var task = await _taskService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = task.Id },
                task
            );
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskDto dto)
        {
            var task = await _taskService.UpdateAsync(id, dto);

            if (task == null)
                return NotFound();

            return Ok(task);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _taskService.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }

        [HttpGet("completed")]
        public async Task<IActionResult> GetCompleted()
        {
            var tasks = await _taskService.GetCompletedAsync();
            return Ok(tasks);
        }

        [HttpGet("not-completed")]
        public async Task<IActionResult> GetNotCompleted()
        {
            var tasks = await _taskService.GetNotCompletedAsync();
            return Ok(tasks);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string title)
        {
            var tasks = await _taskService.SearchAsync(title);
            return Ok(tasks);
        }
    }
}