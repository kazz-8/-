using System.IO;
using System.Text.Json;
using TodoDesktopApp.Models;

namespace TodoDesktopApp.Services;

public sealed class TodoStorageService
{
    private readonly string _savePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "TodoDesktopApp",
        "tasks.json");

    public List<TodoItem> Load()
    {
        if (!File.Exists(_savePath))
        {
            return [];
        }

        try
        {
            var json = File.ReadAllText(_savePath);
            return JsonSerializer.Deserialize<List<TodoItem>>(json) ?? [];
        }
        catch
        {
            return [];
        }
    }

    public void Save(IEnumerable<TodoItem> tasks)
    {
        var directory = Path.GetDirectoryName(_savePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_savePath, json);
    }
}
