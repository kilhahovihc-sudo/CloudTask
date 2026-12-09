using Microsoft.AspNetCore.Mvc;
using CloudTask.Models;
using CloudTask.Dtos;
using CloudTask.Services;

namespace CloudTask.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _service;
    public TasksController(ITaskService service)
    {
        _service = service;
    }

    [HttpGet]
    public ActionResult<List<TaskItem>> GetAll(bool? completed)
        => Ok(_service.GetAll(completed));
    
    [HttpGet("completed")]
    public ActionResult<List<TaskItem>> GetCompleted()
        => Ok(_service.GetAll(true));

[HttpGet("priority/{priority:int}")]
public ActionResult<List<TaskItem>> GetByPriority(int priority)
{
    if (priority < 1 || priority > 3)
        return BadRequest("Приоритет должен быть от 1 до 3");
    return Ok(_service.GetByPriority(priority));
}

    [HttpGet("{id:int}")]
    public ActionResult<TaskItem> GetById(int id)
    {
        var task = _service.GetById(id);
        if (task == null) return NotFound();
        return Ok(task);
    }

    [HttpPost]
    public ActionResult<TaskItem> Create(TaskRequest request)
    {
        var task = _service.Create(request);
        return CreatedAtAction(nameof(GetById),
            new { id = task.Id }, task);
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, TaskRequest request)
    {
        if (!_service.Update(id, request)) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        if (!_service.Delete(id)) return NotFound();
        return NoContent();
    }

    [HttpPatch("{id:int}/complete")]
public IActionResult Complete(int id)
{
    if (!_service.MarkCompleted(id)) return NotFound();
    return NoContent();
}
}