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

        public async Task<IEnumerable<TaskItem>> GetTasksByUserAsync(int userId)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user ID");

            return await _repository.GetTasksByUserAsync(userId);
        }

        public async Task<TaskItem> CreateTaskAsync(CreateTaskDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (string.IsNullOrWhiteSpace(dto.Title))
                throw new ArgumentException("Task title is required");

            // Map DTO to Model
            var task = new TaskItem
            {
                UserId = dto.UserId,
                Title = dto.Title,
                Description = dto.Description,
                DueDate = dto.DueDate,
                Priority = string.IsNullOrWhiteSpace(dto.Priority) ? "Normal" : dto.Priority,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            return await _repository.CreateTaskAsync(task);
        }

        public async Task<TaskItem> UpdateTaskAsync(UpdateTaskDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (dto.Id <= 0)
                throw new ArgumentException("Invalid task ID");

            if (string.IsNullOrWhiteSpace(dto.Title))
                throw new ArgumentException("Task title is required");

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

        public async Task<bool> DeleteTaskAsync(int taskId)
        {
            if (taskId <= 0)
            throw new ArgumentException("Invalid task ID");

            return await _repository.DeleteTaskAsync(taskId);
        }
    }
}