namespace POC_HangFire.Service
{
    public class NotificationService : INotificationService
    {
        public async Task GenerateReportAsync()
        {
            await Task.Delay(1000);
            Console.WriteLine($"Nightly report generated at {DateTime.Now}");
        }

        public Task SendWelcomeEmailAsync(string userEmail)
        {
            Console.WriteLine($"welcome email sent to {userEmail} at {DateTime.Now}");
            return Task.CompletedTask;
        }
    }
}
