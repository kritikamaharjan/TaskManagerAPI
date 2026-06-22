using System.Data;
using Dapper;
using TaskManagerAPI.Models;
using TaskManagerAPI.Data;
using TaskManagerAPI.Repositories.Interfaces;

namespace TaskManagerAPI.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly DbConnectionFactory _db;

        public TaskRepository(DbConnectionFactory db)
        {
            _db = db;
        }
        // public async Task<IEnumerable<TaskItem>> GetAllTasksAsync()
        // {
        //     using (var connection = _db.CreateConnection())
        //     {
        //         var tasks = await connection.QueryAsync<TaskItem>(
        //             "sp_GetAllTasks",
        //             commandType: CommandType.StoredProcedure
        //         );
        //         return tasks;
        //     }
        // }
        public async Task<TaskItem> GetTaskByIdAsync(int id)
        {
            using (var connection = _db.CreateConnection())
            {
                var task = await connection.QueryFirstOrDefaultAsync<TaskItem>(
                    "sp_GetTaskById",
                    new { Id = id },
                    commandType: CommandType.StoredProcedure
                );
                return task;
            }
        }
        public async Task<IEnumerable<TaskItem>> GetTasksByUserAsync(int userId)
        {
            using (var connection = _db.CreateConnection())
            {
                var tasks = await connection.QueryAsync<TaskItem>(
                    "sp_GetTasksByUser",
                    new { UserId = userId },
                    commandType: CommandType.StoredProcedure
                );
                return tasks;
            }
        }

        public async Task<TaskItem> CreateTaskAsync(TaskItem task)
        {
            if (task == null)
                throw new ArgumentNullException(nameof(task));

            using (var connection = _db.CreateConnection())
            {
                await connection.ExecuteAsync(
                    "sp_InsertTask",
                    new { task.UserId, task.Title, task.Description, task.DueDate, task.Priority },
                    commandType: CommandType.StoredProcedure
                );
            }
            return task;
        }

        public async Task<TaskItem> UpdateTaskAsync(int id, TaskItem task)
        {
            using (var connection = _db.CreateConnection())
            {
                await connection.ExecuteAsync(
                    "sp_UpdateTask",
                    new { Id = id, task.Title, task.Description, task.DueDate, task.Priority, task.Status },
                    commandType: CommandType.StoredProcedure
                );
            }
            return task;
        }

        public async Task<bool> DeleteTaskAsync(int id)
        {
            using (var connection = _db.CreateConnection())
            {
                var result = await connection.ExecuteAsync(
                    "sp_DeleteTask",
                    new { Id = id },
                    commandType: CommandType.StoredProcedure
                );
                return result > 0;
            }
        }
    }
}
