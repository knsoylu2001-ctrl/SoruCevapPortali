using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SoruCevapPortali.Models;
using SoruCevapPortali.Repositories;
using SoruCevapPortali.ViewModels;
using System.Security.Claims;

namespace SoruCevapPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AnswerController : Controller
    {
        private readonly AnswerRepository _answerRepository;
        private readonly QuestionRepository _questionRepository;

        public AnswerController(AnswerRepository answerRepository, QuestionRepository questionRepository)
        {
            _answerRepository = answerRepository;
            _questionRepository = questionRepository;
        }

        public IActionResult Index()
        {
            var answers = _answerRepository.GetListWithDetails();
            return View(answers);
        }

        public IActionResult Add()
        {
            ViewBag.Questions = new SelectList(_questionRepository.GetList(), "Id", "Title");
            return View(new AnswerViewModel());
        }

        [HttpPost]
        public IActionResult Add(AnswerViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Questions = new SelectList(_questionRepository.GetList(), "Id", "Title", model.QuestionId);
                return View(model);
            }

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int userId = int.TryParse(userIdClaim, out var parsed) ? parsed : 1;

            var answer = new Answer
            {
                Content = model.Content,
                QuestionId = model.QuestionId,
                UserId = userId,
                IsAccepted = model.IsAccepted,
                IsActive = model.IsActive
            };
            _answerRepository.Add(answer);
            TempData["Success"] = "Cevap eklendi.";
            return RedirectToAction("Index");
        }

        // AJAX ile Doğru Cevap Onayı Değiştirme
        [HttpPost]
        public IActionResult ToggleAccepted(int id)
        {
            var answer = _answerRepository.GetById(id);
            if (answer == null)
            {
                return Json(new { success = false, message = "Cevap bulunamadı." });
            }

            answer.IsAccepted = !answer.IsAccepted;
            _answerRepository.Update(answer);

            return Json(new
            {
                success = true,
                isAccepted = answer.IsAccepted,
                message = answer.IsAccepted ? "Doğru cevap olarak işaretlendi." : "Onay kaldırıldı."
            });
        }

        public IActionResult Delete(int id)
        {
            _answerRepository.Delete(id);
            TempData["Success"] = "Cevap silindi.";
            return RedirectToAction("Index");
        }
    }
}
