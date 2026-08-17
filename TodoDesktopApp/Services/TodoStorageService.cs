using System.IO;
using System.Text;
using System.Text.Json;
using TodoDesktopApp.Models;

namespace TodoDesktopApp.Services;

public sealed class TodoStorageService : ITodoStorageService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private readonly string _savePath;

    public TodoStorageService(string? savePath = null)
    {
        _savePath = savePath ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "TodoDesktopApp",
            "tasks.json");
    }

    public LoadTasksResult Load()
    {
        if (!File.Exists(_savePath))
        {
            return LoadTasksResult.Success([]);
        }

        try
        {
            var json = File.ReadAllText(_savePath);
            var tasks = JsonSerializer.Deserialize<List<TodoItem>>(json, JsonOptions) ?? [];
            return LoadTasksResult.Success(tasks);
        }
        catch (JsonException ex)
        {
            var recoveryPath = TryPreserveCorruptFile();
            var recoveryMessage = recoveryPath is null
                ? string.Empty
                : $"\n破損ファイルは次の場所に保全しました。\n{recoveryPath}";

            return LoadTasksResult.Failure(
                $"保存データの形式が不正なため読み込めませんでした。{recoveryMessage}\n詳細: {ex.Message}",
                recoveryPath);
        }
        catch (Exception ex) when (IsExpectedFileException(ex))
        {
            return LoadTasksResult.Failure($"保存データを読み込めませんでした。\n詳細: {ex.Message}");
        }
    }

    public SaveTasksResult Save(IEnumerable<TodoItem> tasks)
    {
        var tempPath = $"{_savePath}.{Guid.NewGuid():N}.tmp";

        try
        {
            var directory = Path.GetDirectoryName(_savePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var json = JsonSerializer.Serialize(tasks, JsonOptions);
            using (var stream = new FileStream(tempPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            using (var writer = new StreamWriter(stream, new UTF8Encoding(false)))
            {
                writer.Write(json);
                writer.Flush();
                stream.Flush(flushToDisk: true);
            }

            if (File.Exists(_savePath))
            {
                File.Replace(tempPath, _savePath, destinationBackupFileName: null);
            }
            else
            {
                File.Move(tempPath, _savePath);
            }

            return SaveTasksResult.Success();
        }
        catch (Exception ex) when (IsExpectedFileException(ex) || ex is JsonException)
        {
            return SaveTasksResult.Failure($"タスクを保存できませんでした。\n詳細: {ex.Message}");
        }
        finally
        {
            TryDeleteFile(tempPath);
        }
    }

    private string? TryPreserveCorruptFile()
    {
        var recoveryPath = $"{_savePath}.corrupt-{DateTime.UtcNow:yyyyMMddHHmmssfff}.bak";

        try
        {
            File.Copy(_savePath, recoveryPath, overwrite: false);
            return recoveryPath;
        }
        catch (Exception ex) when (IsExpectedFileException(ex))
        {
            return null;
        }
    }

    private static void TryDeleteFile(string path)
    {
        try
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        catch (Exception ex) when (IsExpectedFileException(ex))
        {
            // A stale temporary file is safer than masking the original save result.
        }
    }

    private static bool IsExpectedFileException(Exception ex)
        => ex is IOException
            or UnauthorizedAccessException
            or NotSupportedException
            or System.Security.SecurityException;
}
