using SinavPortali.Models;

namespace _20201132039_SinavPortali.Repositories
{
    public class CourseRepository : GenericRepository<Course>
    {
        public CourseRepository(AppDbContext context) : base(context)
        {
        }
    }
}
