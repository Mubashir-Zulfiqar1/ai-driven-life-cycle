using TaskApi.Models;

namespace TaskApi.Services;

public class TaskStore
{
    private readonly List<TaskItem> _tasks = new();
    private int _nextId = 1;
    private readonly object _lock = new();

    public List<TaskItem> GetAll()
    {
        lock (_lock)
        {
            return _tasks.ToList();
        }
    }

    public TaskItem? GetById(int id)
    {
        lock (_lock)
        {
            return _tasks.FirstOrDefault(t => t.Id == id);
        }
    }

    public TaskItem Add(string title, string priority = "Medium")
    {
        lock (_lock)
        {
            var task = new TaskItem { Id = _nextId++, Title = title, Priority = priority, IsCompleted = false };
            _tasks.Add(task);
            return task;
        }
    }

    public TaskItem? Complete(int id)
    {
        lock (_lock)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task is null)
            {
                return null;
            }
            task.IsCompleted = true;
            return task;
        }
    }
}
