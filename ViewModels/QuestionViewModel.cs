using System.ComponentModel.DataAnnotations;

namespace SoruCevapPortali.ViewModels
{
    public class QuestionViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Soru başlığı zorunludur.")]
        [StringLength(200)]
        [Display(Name = "Soru Başlığı")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soru içeriği zorunludur.")]
        [Display(Name = "Soru İçeriği")]
        public string Content { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kategori seçimi zorunludur.")]
        [Display(Name = "Kategori")]
        public int CategoryId { get; set; }

        [Display(Name = "Aktif mi?")]
        public bool IsActive { get; set; } = true;
    }
}
