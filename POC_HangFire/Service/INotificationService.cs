namespace POC_HangFire.Service
{
    public interface INotificationService
    {
        Task SendWelcomeEmailAsync(string userEmail);
        Task GenerateReportAsync();
    }
}
