using System.ComponentModel.DataAnnotations;

namespace SoruCevapPortali.ViewModels
{
    public class AnswerViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Cevap içeriği zorunludur.")]
        [Display(Name = "Cevap")]
        public string Content { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soru seçimi zorunludur.")]
        [Display(Name = "Soru")]
        public int QuestionId { get; set; }

        [Display(Name = "Doğru Cevap mı?")]
        public bool IsAccepted { get; set; }

        [Display(Name = "Aktif mi?")]
        public bool IsActive { get; set; } = true;
    }
}
