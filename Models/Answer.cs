using System.ComponentModel.DataAnnotations;

namespace SoruCevapPortali.Models
{
    public class Answer : BaseEntity
    {
        [Required]
        public string Content { get; set; } = string.Empty;

        public bool IsAccepted { get; set; } = false;

        public int QuestionId { get; set; }
        public Question? Question { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }
    }
}
