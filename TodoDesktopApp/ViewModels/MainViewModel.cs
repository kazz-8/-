using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using TodoDesktopApp.Commands;
using TodoDesktopApp.Models;
using TodoDesktopApp.Services;

namespace TodoDesktopApp.ViewModels;

public sealed class MainViewModel : ViewModelBase
{
    private readonly TodoStorageService _storageService = new();
    private string _newTaskTitle = string.Empty;

    public MainViewModel()
    {
        AddTaskCommand = new RelayCommand(_ => AddTask(), _ => !string.IsNullOrWhiteSpace(NewTaskTitle));
        DeleteTaskCommand = new RelayCommand(DeleteTask);
        ToggleDoneCommand = new RelayCommand(_ => SaveTasks());

        var loaded = _storageService.Load()
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new TodoItemViewModel(t));

        foreach (var item in loaded)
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
        if (parameter is not TodoItemViewModel item)
        {
            return;
        }

        var result = MessageBox.Show($"「{item.Title}」を削除しますか？", "確認", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (result != MessageBoxResult.Yes)
        {
            return;
        }

        Tasks.Remove(item);
        SaveTasks();
    }

    private void SaveTasks()
    {
        _storageService.Save(Tasks.Select(t => t.ToModel()));
    }
}
