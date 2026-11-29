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
    public class QuestionController : Controller
    {
        private readonly QuestionRepository _questionRepository;
        private readonly CategoryRepository _categoryRepository;

        public QuestionController(QuestionRepository questionRepository, CategoryRepository categoryRepository)
        {
            _questionRepository = questionRepository;
            _categoryRepository = categoryRepository;
        }

        public IActionResult Index()
        {
            var questions = _questionRepository.GetListWithDetails();
            return View(questions);
        }

        public IActionResult Add()
        {
            ViewBag.Categories = new SelectList(_categoryRepository.GetList(), "Id", "Name");
            return View(new QuestionViewModel());
        }

        [HttpPost]
        public IActionResult Add(QuestionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(_categoryRepository.GetList(), "Id", "Name", model.CategoryId);
                return View(model);
            }

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int userId = int.TryParse(userIdClaim, out var parsed) ? parsed : 1;

            var question = new Question
            {
                Title = model.Title,
                Content = model.Content,
                CategoryId = model.CategoryId,
                UserId = userId,
                IsActive = model.IsActive
            };
            _questionRepository.Add(question);
            TempData["Success"] = "Soru başarıyla eklendi.";
            return RedirectToAction("Index");
        }

        public IActionResult Update(int id)
        {
            var question = _questionRepository.GetById(id);
            if (question == null) return NotFound();

            ViewBag.Categories = new SelectList(_categoryRepository.GetList(), "Id", "Name", question.CategoryId);
            var vm = new QuestionViewModel
            {
                Id = question.Id,
                Title = question.Title,
                Content = question.Content,
                CategoryId = question.CategoryId,
                IsActive = question.IsActive
            };
            return View(vm);
        }

        [HttpPost]
        public IActionResult Update(QuestionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(_categoryRepository.GetList(), "Id", "Name", model.CategoryId);
                return View(model);
            }

            var question = _questionRepository.GetById(model.Id);
            if (question == null) return NotFound();

            question.Title = model.Title;
            question.Content = model.Content;
            question.CategoryId = model.CategoryId;
            question.IsActive = model.IsActive;

            _questionRepository.Update(question);
            TempData["Success"] = "Soru güncellendi.";
            return RedirectToAction("Index");
        }

        // AJAX ile Aktif / Pasif Durumu Değiştirme
        [HttpPost]
        public IActionResult ToggleStatus(int id)
        {
            var question = _questionRepository.GetById(id);
            if (question == null)
            {
                return Json(new { success = false, message = "Soru bulunamadı." });
            }

            question.IsActive = !question.IsActive;
            _questionRepository.Update(question);

            return Json(new
            {
                success = true,
                isActive = question.IsActive,
                message = question.IsActive ? "Soru aktif yapıldı." : "Soru pasif yapıldı."
            });
        }

        // AJAX ile Soru Silme
        [HttpPost]
        public IActionResult DeleteAjax(int id)
        {
            var question = _questionRepository.GetById(id);
            if (question == null)
            {
                return Json(new { success = false, message = "Soru bulunamadı." });
            }

            _questionRepository.Delete(id);
            return Json(new { success = true, message = "Soru başarıyla silindi." });
        }
    }
}
