using TodoDesktopApp.Models;

namespace TodoDesktopApp.Services;

public sealed record LoadTasksResult(
    bool IsSuccess,
    IReadOnlyList<TodoItem> Tasks,
    string? ErrorMessage = null,
    string? RecoveryFilePath = null)
{
    public static LoadTasksResult Success(IReadOnlyList<TodoItem> tasks) => new(true, tasks);
    public static LoadTasksResult Failure(string message, string? recoveryFilePath = null)
        => new(false, [], message, recoveryFilePath);
}

public sealed record SaveTasksResult(bool IsSuccess, string? ErrorMessage = null)
{
    public static SaveTasksResult Success() => new(true);
    public static SaveTasksResult Failure(string message) => new(false, message);
}
