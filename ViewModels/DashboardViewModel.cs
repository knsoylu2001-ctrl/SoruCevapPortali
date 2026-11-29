using SoruCevapPortali.Models;

namespace SoruCevapPortali.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalCategories { get; set; }
        public int TotalQuestions { get; set; }
        public int TotalAnswers { get; set; }
        public int TotalUsers { get; set; }
        public List<Question> RecentQuestions { get; set; } = new();
    }
}
