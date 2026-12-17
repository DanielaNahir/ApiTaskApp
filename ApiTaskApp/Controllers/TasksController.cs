using Microsoft.AspNetCore.Mvc;
using ApiTaskApp.DTOs.Task;
using ApiTaskApp.Service.Task;
using ApiTaskApp.Interfaces;

[Route("api/[controller]")]
[ApiController]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;
    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    // GET: api/Task
    /// <summary>
    ///  Get all tasks.
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ResponseTaskDto>>> GetTask()
    {
        var tasks = await _taskService.GetAllTask();
        return Ok(tasks);
    }

    // GET: api/Task/5
    /// <summary>
    /// Gets a task by its ID.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ResponseTaskDto>> GetTaskId(int id)
    {
        var task = await _taskService.GetTaskId(id);

        if (task == null)
        {
            return NotFound();
        }

        return Ok(task);
    }

    // PUT: api/Task/5
    /// <summary>
    /// Updates a task by its ID.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="updateTaskDto"></param>
    /// <returns></returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<ResponseTaskDto>> UpdateTask(int id, UpdateTaskDto updateTaskDto)
    {
        var task = await _taskService.UpdateTask(id, updateTaskDto);

        if (task == null)
        {
            return NotFound();
        }

        return Ok(task);
    }

    // POST: api/Task
    /// <summary>
    /// Creates a new task.
    /// </summary>
    /// <param name="createTaskDto"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<ActionResult<ResponseTaskDto>> CreateTask(CreateTaskDto createTaskDto)
    {
        var task = await _taskService.CreateTask(createTaskDto);

        return CreatedAtAction("GetTaskId", new { id = task.Id }, task);
    }

    // DELETE: api/Task/5
    /// <summary>
    /// Deletes a task by its ID.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTask(int id)
    {
        var task = await _taskService.DeleteTask(id);
        if (task == false)
        {
            return NotFound();
        }

        return NoContent();
    }
}
