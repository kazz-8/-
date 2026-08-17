using TodoDesktopApp.Models;

namespace TodoDesktopApp.ViewModels;

public sealed class TodoItemViewModel : ViewModelBase
{
    private readonly TodoItem _model;

    public TodoItemViewModel(TodoItem model)
    {
        _model = model;
    }

    public Guid Id => _model.Id;

    public string Title => _model.Title;

    public bool IsDone
    {
        get => _model.IsDone;
        set
        {
            if (_model.IsDone == value)
            {
                return;
            }

            _model.IsDone = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(StatusColor));
            OnPropertyChanged(nameof(TitleDecoration));
        }
    }

    public DateTime CreatedAt => _model.CreatedAt;

    public string CreatedAtText => CreatedAt.ToString("yyyy/MM/dd HH:mm");

    public string StatusColor => IsDone ? "#9CA3AF" : "#111827";

    public string TitleDecoration => IsDone ? "Strikethrough" : "None";

    public TodoItem ToModel() => _model;
}
