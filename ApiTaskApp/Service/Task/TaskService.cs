using ApiTaskApp.Context;
using ApiTaskApp.DTOs.Task;
using ApiTaskApp.Interfaces;
using Microsoft.EntityFrameworkCore;
using TaskEntity = ApiTaskApp.Models.Task;

namespace ApiTaskApp.Service.Task
{
    public class TaskService : ITaskService
    {
        private readonly AppDbContext _context;
        public TaskService(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }

        public async Task<IEnumerable<ResponseTaskDto>> GetAllTask()
        {
            var tasks = await _context.Tasks.Select(t => new ResponseTaskDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Priority = t.Priority,
                CreationDate = t.CreationDate

            }).ToListAsync();
            return tasks;
        }

        public async Task<ResponseTaskDto?> GetTaskId(int id)
        {
            var taskId = await _context.Tasks.FindAsync(id);

            if (taskId == null)
            {
                return null;
            }

            var task = new ResponseTaskDto
            {
                Id = taskId.Id,
                Title = taskId.Title,
                Description = taskId.Description,
                Priority = taskId.Priority,
                CreationDate = taskId.CreationDate
            };

            return task;
        }

        public async Task<ResponseTaskDto?> UpdateTask(int id, UpdateTaskDto updateTaskDto)
        {
            var task = await _context.Tasks.FindAsync(id);

            if (task == null)
            {
                return null;
            }

            task.Title = updateTaskDto.Title;
            task.Description = updateTaskDto.Description;
            task.Priority = updateTaskDto.Priority;

            await _context.SaveChangesAsync();

            var responseTaskDto = new ResponseTaskDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Priority = task.Priority,
                CreationDate = task.CreationDate
            };
            return responseTaskDto;
        }

        public async Task<ResponseTaskDto> CreateTask(CreateTaskDto createTaskDto)
        {
            var task = new TaskEntity
            {
                Title = createTaskDto.Title,
                Description = createTaskDto.Description,
                Priority = createTaskDto.Priority
            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            var responseTaskDto = new ResponseTaskDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Priority = task.Priority,
                CreationDate = task.CreationDate
            };

            return responseTaskDto;
        }

        public async Task<bool> DeleteTask(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
            {
                return false;
            }

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
