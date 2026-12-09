using CloudTask.Models;
using CloudTask.Dtos;

namespace CloudTask.Services;

public interface ITaskService
{
    List<TaskItem> GetAll(bool? completed = null);
    List<TaskItem> GetByPriority(int priority);
    TaskItem? GetById(int id);
    TaskItem Create(TaskRequest request);
    bool Update(int id, TaskRequest request);
    bool Delete(int id);
    bool MarkCompleted(int id);
}