using System.Windows;

namespace TodoDesktopApp.Services;

public sealed class MessageBoxUserInteractionService : IUserInteractionService
{
    public bool ConfirmDelete(string taskTitle)
        => MessageBox.Show(
            $"「{taskTitle}」を削除しますか？",
            "確認",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question) == MessageBoxResult.Yes;

    public void ShowError(string message)
        => MessageBox.Show(message, "エラー", MessageBoxButton.OK, MessageBoxImage.Error);
}
