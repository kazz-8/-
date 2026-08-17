using TodoDesktopApp.Models;

namespace TodoDesktopApp.Services;

public interface ITodoStorageService
{
    LoadTasksResult Load();
    SaveTasksResult Save(IEnumerable<TodoItem> tasks);
}
