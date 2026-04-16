using Hangfire;
using Microsoft.AspNetCore.Mvc;
using POC_HangFire.Service;

namespace POC_HangFire.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobsController : ControllerBase
    {
        private readonly IBackgroundJobClient _backgroundJob;
        private readonly IRecurringJobManager _recurringJob;

        public JobsController(IBackgroundJobClient backgroundJobs, IRecurringJobManager recurringJobs)
        {
            _backgroundJob = backgroundJobs;
            _recurringJob = recurringJobs;
        }

        [HttpPost("Welcome")]
        public IActionResult SendWelcomeEmail([FromBody] string email)
        {
            var jobId = _backgroundJob.Enqueue<INotificationService>(
                 s => s.SendWelcomeEmailAsync(email));
            return Accepted(new { JobId = jobId, Status = "Email queued for processing." });
        }

        [HttpPost("welcome-delayed")]
        public IActionResult SendFollowUpEmail([FromBody] string email)
        {
            var jobId = _backgroundJob.Schedule<INotificationService>(
                s => s.SendWelcomeEmailAsync(email),
                TimeSpan.FromSeconds(20));

            return Accepted(new { JobId = jobId, Status = "Follow-up email scheduled." });
        }

        [HttpPost("Report")]
        public IActionResult GenerateReport()
        {
            _recurringJob.AddOrUpdate<INotificationService>("report-job",
               s => s.GenerateReportAsync(), Cron.Minutely);

            return Ok(new { Status = "report generation scheduled." });
        }



    }
}
