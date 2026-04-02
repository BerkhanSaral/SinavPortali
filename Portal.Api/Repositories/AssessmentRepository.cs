using SinavPortali.Models;

namespace _20201132039_SinavPortali.Repositories
{
    public class AssessmentRepository : GenericRepository<Assessment>
    {
        public AssessmentRepository(AppDbContext context) : base(context)
        {
        }
    }
}
