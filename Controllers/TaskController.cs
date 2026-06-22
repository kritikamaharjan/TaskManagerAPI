using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using TaskManagerAPI.Services;
using TaskManagerAPI.DTOs;

namespace TaskManagerAPI.Controllers
{
    [ApiController]
    [Route("api/tasks")]
    [Authorize]
    public class TaskController : ControllerBase
    {
        private readonly TaskService _service;

        public TaskController(TaskService service)
        {
            _service = service;
        }
        // [HttpGet]
        // public async Task<IActionResult> GetAllTasks()
        // {
        //     var tasks = await _service.GetAllTasksAsync();
        //     var response = tasks.Select(task => new TaskResponseDto
        //     {
        //         Id = task.Id,
        //         Title = task.Title,
        //         Status = task.Status,
        //         Priority = task.Priority,
        //         DueDate = task.DueDate
        //     }).ToList();

        //     return Ok(response);
        // }
        // [HttpGet("{id}")]
        // public async Task<IActionResult> GetTaskById(int id)
        // {
        //     var task = await _service.GetTaskByIdAsync(id);
        //     if (task == null)
        //         return NotFound("Task not found");

        //     var response = new TaskResponseDto
        //     {
        //         Id = task.Id,
        //         Title = task.Title,
        //         Status = task.Status,
        //         Priority = task.Priority,
        //         DueDate = task.DueDate
        //     };

        //     return Ok(response);
        // }
        [HttpGet("my-tasks")]
        public async Task<IActionResult> GetMyTasks()
        {
            int userId = int.Parse(User.FindFirst("id")?.Value); // get from JWT
            var tasks = await _service.GetTasksByUserAsync(userId);

            var response = tasks.Select(task => new TaskResponseDto
            {
                Id = task.Id,
                Title = task.Title,
                Status = task.Status,
                Priority = task.Priority,
                DueDate = task.DueDate
            }).ToList();

            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTask([FromBody] CreateTaskDto dto)
        {
            int userId = int.Parse(User.FindFirst("id")?.Value); // JWT user ID
            var result = await _service.CreateTaskAsync(dto, userId); // pass userId to service
            return Ok(result);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, [FromBody] UpdateTaskDto dto)
        {
            if (id != dto.Id)
                return BadRequest("ID mismatch");

            int userId = int.Parse(User.FindFirst("id")?.Value); // JWT user ID
            var result = await _service.UpdateTaskAsync(dto, userId); // pass userId
            return Ok(result);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            int userId = int.Parse(User.FindFirst("id")?.Value); // JWT user ID
            var result = await _service.DeleteTaskAsync(id, userId);
            if (!result)
                return NotFound("Task not found");
            
            return Ok(new { message = "Task deleted successfully" });
        }
    }
}