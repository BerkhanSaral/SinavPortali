using Microsoft.AspNetCore.Mvc;

namespace Portal.UI.Controllers
{
    public class QuestionController : Controller
    {
        private readonly ILogger<AdminController> _logger;
        private readonly IConfiguration _configuration;
        public QuestionController(ILogger<AdminController> logger, IConfiguration configuration = null)
        {
            _logger = logger;
            _configuration = configuration;
        }
        public IActionResult Manage(int assessmentId)
        {
            _logger.LogInformation($"Manage method called with assessmentId = {assessmentId}");
            ViewBag.AssessmentId = assessmentId;
            ViewBag.ApiBaseURL = _configuration["ApiBaseUrl"];
            return View();
        }
    }
}
