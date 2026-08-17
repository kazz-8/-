using System.Collections.ObjectModel;
using System.Windows.Input;
using TodoDesktopApp.Commands;
using TodoDesktopApp.Models;
using TodoDesktopApp.Services;

namespace TodoDesktopApp.ViewModels;

public sealed class MainViewModel : ViewModelBase
{
    private readonly ITodoStorageService _storageService;
    private readonly IUserInteractionService _userInteraction;
    private string _newTaskTitle = string.Empty;

    public MainViewModel(
        ITodoStorageService storageService,
        IUserInteractionService userInteraction)
    {
        _storageService = storageService;
        _userInteraction = userInteraction;

        AddTaskCommand = new RelayCommand(_ => AddTask(), _ => !string.IsNullOrWhiteSpace(NewTaskTitle));
        DeleteTaskCommand = new RelayCommand(DeleteTask);
        ToggleDoneCommand = new RelayCommand(_ => SaveTasks());

        var loadResult = _storageService.Load();
        if (!loadResult.IsSuccess)
        {
            _userInteraction.ShowError(loadResult.ErrorMessage ?? "タスクを読み込めませんでした。");
            return;
        }

        foreach (var item in loadResult.Tasks
                     .OrderByDescending(t => t.CreatedAt)
                     .Select(t => new TodoItemViewModel(t)))
        {
            Tasks.Add(item);
        }
    }

    public ObservableCollection<TodoItemViewModel> Tasks { get; } = [];

    public string NewTaskTitle
    {
        get => _newTaskTitle;
        set
        {
            if (_newTaskTitle == value)
            {
                return;
            }

            _newTaskTitle = value;
            OnPropertyChanged();
        }
    }

    public ICommand AddTaskCommand { get; }
    public ICommand DeleteTaskCommand { get; }
    public ICommand ToggleDoneCommand { get; }

    private void AddTask()
    {
        var title = NewTaskTitle.Trim();
        if (string.IsNullOrWhiteSpace(title))
        {
            return;
        }

        var item = new TodoItem
        {
            Title = title,
            IsDone = false,
            CreatedAt = DateTime.Now
        };

        Tasks.Insert(0, new TodoItemViewModel(item));
        NewTaskTitle = string.Empty;
        SaveTasks();
    }

    private void DeleteTask(object? parameter)
    {
        if (parameter is not TodoItemViewModel item ||
            !_userInteraction.ConfirmDelete(item.Title))
        {
            return;
        }

        Tasks.Remove(item);
        SaveTasks();
    }

    private void SaveTasks()
    {
        var result = _storageService.Save(Tasks.Select(t => t.ToModel()));
        if (!result.IsSuccess)
        {
            _userInteraction.ShowError(result.ErrorMessage ?? "タスクを保存できませんでした。");
        }
    }
}
