using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoruCevapPortali.Repositories;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly CategoryRepository _categoryRepository;
        private readonly QuestionRepository _questionRepository;
        private readonly AnswerRepository _answerRepository;
        private readonly UserRepository _userRepository;

        public AdminController(
            CategoryRepository categoryRepository,
            QuestionRepository questionRepository,
            AnswerRepository answerRepository,
            UserRepository userRepository)
        {
            _categoryRepository = categoryRepository;
            _questionRepository = questionRepository;
            _answerRepository = answerRepository;
            _userRepository = userRepository;
        }

        public IActionResult Index()
        {
            var model = new DashboardViewModel
            {
                TotalCategories = _categoryRepository.Count(),
                TotalQuestions = _questionRepository.Count(),
                TotalAnswers = _answerRepository.Count(),
                TotalUsers = _userRepository.Count(),
                RecentQuestions = _questionRepository.GetListWithDetails().Take(5).ToList()
            };
            return View(model);
        }
    }
}
