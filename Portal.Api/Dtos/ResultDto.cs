using System.ComponentModel.DataAnnotations;

namespace SinavPortali.Dtos
{
    public class ResultDto
    {
        [Key]
        public int Id { get; set; }
        public int Score { get; set; }
        public int AssessmentId { get; set; }

        public string UserId { get; set; }
    }
}
