using TodoDesktopApp.Models;
using TodoDesktopApp.Services;
using TodoDesktopApp.ViewModels;
using Xunit;

namespace TodoDesktopApp.Tests;

public sealed class MainViewModelTests
{
    [Fact]
    public void AddTask_TrimsTitleAndSaves()
    {
        var storage = new FakeStorageService();
        var interaction = new FakeUserInteractionService();
        var viewModel = new MainViewModel(storage, interaction) { NewTaskTitle = "  新しいタスク  " };

        viewModel.AddTaskCommand.Execute(null);

        Assert.Equal("新しいタスク", Assert.Single(viewModel.Tasks).Title);
        Assert.Equal(1, storage.SaveCount);
    }

    [Fact]
    public void DeleteTask_WhenConfirmationIsRejected_DoesNotDeleteOrSave()
    {
        var storage = new FakeStorageService
        {
            LoadResult = LoadTasksResult.Success([new TodoItem { Title = "残す" }])
        };
        var interaction = new FakeUserInteractionService { ConfirmDeleteResult = false };
        var viewModel = new MainViewModel(storage, interaction);

        viewModel.DeleteTaskCommand.Execute(Assert.Single(viewModel.Tasks));

        Assert.Single(viewModel.Tasks);
        Assert.Equal(0, storage.SaveCount);
    }

    [Fact]
    public void SaveFailure_IsReportedToUser()
    {
        var storage = new FakeStorageService { SaveResult = SaveTasksResult.Failure("保存エラー") };
        var interaction = new FakeUserInteractionService();
        var viewModel = new MainViewModel(storage, interaction) { NewTaskTitle = "タスク" };

        viewModel.AddTaskCommand.Execute(null);

        Assert.Equal("保存エラー", interaction.LastError);
    }

    private sealed class FakeStorageService : ITodoStorageService
    {
        public LoadTasksResult LoadResult { get; set; } = LoadTasksResult.Success([]);
        public SaveTasksResult SaveResult { get; set; } = SaveTasksResult.Success();
        public int SaveCount { get; private set; }
        public LoadTasksResult Load() => LoadResult;
        public SaveTasksResult Save(IEnumerable<TodoItem> tasks) { SaveCount++; return SaveResult; }
    }

    private sealed class FakeUserInteractionService : IUserInteractionService
    {
        public bool ConfirmDeleteResult { get; set; }
        public string? LastError { get; private set; }
        public bool ConfirmDelete(string taskTitle) => ConfirmDeleteResult;
        public void ShowError(string message) => LastError = message;
    }
}
