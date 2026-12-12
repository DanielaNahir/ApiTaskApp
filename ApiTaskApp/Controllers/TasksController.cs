using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiTaskApp.Models;
using ApiTaskApp.Context;
using Task = ApiTaskApp.Models.Task;
using ApiTaskApp.DTOs.Task;
using Microsoft.AspNetCore.Http.HttpResults;

[Route("api/[controller]")]
[ApiController]
public class TasksController : ControllerBase
{
    private readonly AppDbContext _context;
    public TasksController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Task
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
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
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
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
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

    private bool TaskExists(int id)
    {
        return _context.Tasks.Any(e => e.Id == id);
    }
}
