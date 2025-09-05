namespace EscolaApp2.Services
{
    public class NotificationService
    {
        public event Action<string, string>? OnNotification;

        public void ShowSuccess(string message)
        {
            OnNotification?.Invoke("success", message);
        }

        public void ShowError(string message)
        {
            OnNotification?.Invoke("error", message);
        }

        public void ShowInfo(string message)
        {
            OnNotification?.Invoke("info", message);
        }

        public void ShowWarning(string message)
        {
            OnNotification?.Invoke("warning", message);
        }
    }
}
