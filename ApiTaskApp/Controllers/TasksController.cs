using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiTaskApp.Models;
using ApiTaskApp.Context;
using Task = ApiTaskApp.Models.Task;
using ApiTaskApp.DTOs.Task;
using Microsoft.AspNetCore.Http.HttpResults;
using ApiTaskApp.Service.Task;

[Route("api/[controller]")]
[ApiController]
public class TasksController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly TaskService _taskService;
    public TasksController(AppDbContext context, TaskService taskService)
    {
        _context = context;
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
        var tasks = await _context.Tasks.Select(t => new ResponseTaskDto
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            Priority = t.Priority,
            CreationDate = t.CreationDate

        }).ToListAsync();
        return Ok(tasks);
    }

    // GET: api/Task/5
    /// <summary>
    /// Gets a task by its ID.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ResponseTaskDto>> GetTaskId(int id)
    {
        var taskId = await _context.Tasks.FindAsync(id);

        if (taskId == null)
        {
            return NotFound();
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

    // PUT: api/Task/5
    /// <summary>
    /// Updates a task by its ID.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="updateTaskDto"></param>
    /// <returns></returns>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTask(int id, UpdateTaskDto updateTaskDto)
    {
        var task = await _context.Tasks.FindAsync(id);

        if (task == null)
        {
            return NotFound();
        }

        task.Title = updateTaskDto.Title;
        task.Description = updateTaskDto.Description;
        task.Priority = updateTaskDto.Priority;

        await _context.SaveChangesAsync();

        return NoContent();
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
        var task = new Task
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

        return CreatedAtAction("GetTaskId", new { id = task.Id }, responseTaskDto);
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
        var task = await _context.Tasks.FindAsync(id);
        if (task == null)
        {
            return NotFound();
        }

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Verifies if a task exists by its ID.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    private bool TaskExists(int id)
    {
        return _context.Tasks.Any(e => e.Id == id);
    }
}
