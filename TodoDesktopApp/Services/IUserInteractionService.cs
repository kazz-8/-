namespace TodoDesktopApp.Services;

public interface IUserInteractionService
{
    bool ConfirmDelete(string taskTitle);
    void ShowError(string message);
}
