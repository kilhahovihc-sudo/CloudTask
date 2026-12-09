using CloudTask.Models;
using CloudTask.Dtos;

namespace CloudTask.Services;

public class TaskService : ITaskService
{
    private readonly object _gate = new();
    private readonly List<TaskItem> _tasks = new()
{
    new() { Id = 1, Title = "Изучить Azure App Service",
            Description = "Прочитать документацию, сделать конспект",
            IsCompleted = false, Priority = 1 },
    new() { Id = 2, Title = "Создать API на ASP.NET Core",
            Description = "Контроллер + сервис + DTO",
            IsCompleted = true,  Priority = 3 },
    new() { Id = 3, Title = "Сделать DTO с валидацией",
            Description = "[Required], [StringLength(100)], [Range(1,3)]",
            IsCompleted = true,  Priority = 2 },
    new() { Id = 4, Title = "Подключить DI (Singleton)",
            Description = "AddSingleton<ITaskService, TaskService>",
            IsCompleted = true,  Priority = 2 },
    new() { Id = 5, Title = "Настроить ProblemDetails",
            Description = "AddProblemDetails + UseExceptionHandler",
            IsCompleted = false, Priority = 1 },
    new() { Id = 6, Title = "Проверить CRUD через PowerShell",
            Description = "GET, POST, PUT, PATCH, DELETE + коды ответов",
            IsCompleted = false, Priority = 3 },
    new() { Id = 7, Title = "Сдать лабораторную работу",
            Description = "Скриншоты 200/201/204/400/404",
            IsCompleted = false, Priority = 3 },
    new() { Id = 8, Title = "Подготовиться к лекции 7",
            Description = "Azure App Service / БД",
            IsCompleted = false, Priority = 1 }
};
private int _nextId = 9;

private static TaskItem Copy(TaskItem t) => new()
{
    Id = t.Id,
    Title = t.Title,
    Description = t.Description,
    IsCompleted = t.IsCompleted,
    Priority = t.Priority
};

    public List<TaskItem> GetAll(bool? completed = null)
    {
        lock (_gate)
            return _tasks.Where(t => completed == null ||
                t.IsCompleted == completed).Select(Copy).ToList();
    }

    public TaskItem? GetById(int id)
    {
        lock (_gate)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            return task == null ? null : Copy(task);
        }
    }
    public TaskItem Create(TaskRequest request)
    {
        lock (_gate)
        {
var task = new TaskItem
{
    Id = _nextId++,
    Title = request.Title.Trim(),
    Description = request.Description?.Trim() ?? string.Empty,
    IsCompleted = request.IsCompleted,
    Priority = request.Priority
};
            _tasks.Add(task);
            return Copy(task);
        }
    }

    public bool Update(int id, TaskRequest request)
    {
        lock (_gate)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task == null) return false;
task.Title = request.Title.Trim();
task.Description = request.Description?.Trim() ?? string.Empty;
task.IsCompleted = request.IsCompleted;
task.Priority = request.Priority;
            return true;
        }
    }

    public bool Delete(int id)
    {
        lock (_gate)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            return task != null && _tasks.Remove(task);
        }
    }

    public List<TaskItem> GetByPriority(int priority)
{
    lock (_gate)
        return _tasks.Where(t => t.Priority == priority).Select(Copy).ToList();
}
public bool MarkCompleted(int id)
{
    lock (_gate)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task == null) return false;
        task.IsCompleted = true;
        return true;
    }
}
}