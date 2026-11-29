using Microsoft.EntityFrameworkCore;
using SoruCevapPortali.Models;

namespace SoruCevapPortali.Repositories
{
    public class AnswerRepository : GenericRepository<Answer>
    {
        public AnswerRepository(AppDbContext context) : base(context) { }

        public List<Answer> GetListWithDetails()
        {
            return _context.Answers
                .Include(a => a.Question)
                .Include(a => a.User)
                .OrderByDescending(a => a.CreatedDate)
                .ToList();
        }
    }
}
