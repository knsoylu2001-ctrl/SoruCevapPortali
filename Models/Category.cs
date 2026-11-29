using System.ComponentModel.DataAnnotations;

namespace SoruCevapPortali.Models
{
    public class Category : BaseEntity
    {
        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Description { get; set; }

        public ICollection<Question> Questions { get; set; } = new List<Question>();
    }
}
