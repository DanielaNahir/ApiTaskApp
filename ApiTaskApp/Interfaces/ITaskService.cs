using ApiTaskApp.DTOs.Task;

namespace ApiTaskApp.Interfaces
{
    public interface ITaskService
    {
        public Task<IEnumerable<ResponseTaskDto>> GetAllTask();
        public Task<ResponseTaskDto?> GetTaskId(int id);

        public Task<ResponseTaskDto?> UpdateTask(int id, UpdateTaskDto updateTaskDto);

        public Task<ResponseTaskDto> CreateTask(CreateTaskDto createTaskDto);

        public Task<bool> DeleteTask(int id);
    }
}
