using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TaskManagerAPI.Models;
using TaskManagerAPI.Data;
using TaskManagerAPI.DTOs;
using TaskManagerAPI.Repositories.Interfaces;

namespace TaskManagerAPI.Services
{
    public class TaskService
    {
        private readonly ITaskRepository _repository;

        public TaskService(ITaskRepository repository)
        {
            _repository = repository;
        }
        // public async Task<IEnumerable<TaskItem>> GetAllTasksAsync()
        // {
        //     return await _repository.GetAllTasksAsync();
        // }
        // public async Task<TaskItem> GetTaskByIdAsync(int id)
        // {
        //     if (id <= 0)
        //         throw new ArgumentException("Invalid task ID");

        //     return await _repository.GetTaskByIdAsync(id);
        // }
        public async Task<IEnumerable<TaskItem>> GetTasksByUserAsync(int userId)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user ID");

            return await _repository.GetTasksByUserAsync(userId);
        }

        public async Task<TaskItem> CreateTaskAsync(CreateTaskDto dto, int userId)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (string.IsNullOrWhiteSpace(dto.Title))
                throw new ArgumentException("Task title is required");

            // Map DTO to Model
            var task = new TaskItem
            {
                UserId = userId,
                Title = dto.Title,
                Description = dto.Description,
                DueDate = dto.DueDate,
                Priority = string.IsNullOrWhiteSpace(dto.Priority) ? "Normal" : dto.Priority,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            return await _repository.CreateTaskAsync(task);
        }

        public async Task<TaskItem> UpdateTaskAsync(UpdateTaskDto dto, int userId)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (dto.Id <= 0)
                throw new ArgumentException("Invalid task ID");

            if (string.IsNullOrWhiteSpace(dto.Title))
                throw new ArgumentException("Task title is required");

            // Check if task exists and belongs to user
            var existingTask = await _repository.GetTaskByIdAsync(dto.Id);
            if (existingTask == null)
                throw new ArgumentException("Task not found");

            if (existingTask.UserId != userId)
                throw new UnauthorizedAccessException("You can only update your own tasks");

            // Map DTO to Model
            var task = new TaskItem
            {
                Id = dto.Id,
                Title = dto.Title,
                Description = dto.Description,
                DueDate = dto.DueDate,
                Priority = dto.Priority,
                Status = dto.Status
            };

            return await _repository.UpdateTaskAsync(task.Id, task);
        }

        public async Task<bool> DeleteTaskAsync(int taskId, int userId)
        {
            if (taskId <= 0)
                throw new ArgumentException("Invalid task ID");

            // Check if task exists and belongs to user
            var existingTask = await _repository.GetTaskByIdAsync(taskId);
            if (existingTask == null)
                return false;

            if (existingTask.UserId != userId)
                throw new UnauthorizedAccessException("You can only delete your own tasks");

            return await _repository.DeleteTaskAsync(taskId);
        }
    }
}