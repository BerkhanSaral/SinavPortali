using SinavPortali.Models;

namespace _20201132039_SinavPortali.Repositories
{
    public class QuestionRepository : GenericRepository<Question>
    {
        public QuestionRepository(AppDbContext context) : base(context)
        {
        }
    }
}
