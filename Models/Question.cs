using System.ComponentModel.DataAnnotations;

namespace SoruCevapPortali.Models
{
    public class Question : BaseEntity
    {
        [Required, StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        public int ViewCount { get; set; } = 0;

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }

        public ICollection<Answer> Answers { get; set; } = new List<Answer>();
    }
}
