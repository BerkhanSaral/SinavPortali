using System.ComponentModel.DataAnnotations;

namespace SinavPortali.Dtos
{
    public class AssessmentDto
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int CourseId { get; set; }
    }
}
