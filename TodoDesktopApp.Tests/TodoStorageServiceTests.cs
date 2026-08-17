using TodoDesktopApp.Models;
using TodoDesktopApp.Services;
using Xunit;

namespace TodoDesktopApp.Tests;

public sealed class TodoStorageServiceTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), $"TodoDesktopAppTests-{Guid.NewGuid():N}");

    [Fact]
    public void SaveAndLoad_RoundTripsAllPersistedFields()
    {
        var path = Path.Combine(_directory, "tasks.json");
        var service = new TodoStorageService(path);
        var expected = new TodoItem
        {
            Id = Guid.NewGuid(), Title = "確認", IsDone = true,
            CreatedAt = new DateTime(2026, 8, 17, 10, 30, 0),
            DueDate = new DateTime(2026, 8, 20)
        };

        var saveResult = service.Save([expected]);
        var loadResult = service.Load();

        Assert.True(saveResult.IsSuccess, saveResult.ErrorMessage);
        Assert.True(loadResult.IsSuccess, loadResult.ErrorMessage);
        var actual = Assert.Single(loadResult.Tasks);
        Assert.Equal(expected.Id, actual.Id);
        Assert.Equal(expected.Title, actual.Title);
        Assert.Equal(expected.IsDone, actual.IsDone);
        Assert.Equal(expected.CreatedAt, actual.CreatedAt);
        Assert.Equal(expected.DueDate, actual.DueDate);
    }

    [Fact]
    public void Load_WhenFileDoesNotExist_ReturnsEmptySuccess()
    {
        var result = new TodoStorageService(Path.Combine(_directory, "missing.json")).Load();
        Assert.True(result.IsSuccess);
        Assert.Empty(result.Tasks);
    }

    [Fact]
    public void Load_WhenJsonIsMalformed_ReturnsFailureAndPreservesBackup()
    {
        Directory.CreateDirectory(_directory);
        var path = Path.Combine(_directory, "tasks.json");
        File.WriteAllText(path, "{invalid json");

        var result = new TodoStorageService(path).Load();

        Assert.False(result.IsSuccess);
        Assert.NotNull(result.RecoveryFilePath);
        Assert.True(File.Exists(result.RecoveryFilePath));
        Assert.Equal("{invalid json", File.ReadAllText(result.RecoveryFilePath!));
        Assert.Equal("{invalid json", File.ReadAllText(path));
    }

    [Fact]
    public void Save_WhenDestinationIsDirectory_ReturnsFailureInsteadOfThrowing()
    {
        Directory.CreateDirectory(_directory);
        var result = new TodoStorageService(_directory).Save([new TodoItem { Title = "保存失敗" }]);
        Assert.False(result.IsSuccess);
        Assert.NotNull(result.ErrorMessage);
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory)) Directory.Delete(_directory, recursive: true);
    }
}
