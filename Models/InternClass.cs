using Microsoft.AspNetCore.Http;

namespace K_assign.Models
{
    public class InternClass
    {
        public int InternId { get; set; }
        public string? InternName { get; set; }
        public string? Gender { get; set; }
        public int TopicId { get; set; }
        public DateTime DateOfPresentation { get; set; }
        public bool Status { get; set; }
        public string? TopicImage { get; set; }

        public IFormFile? TopicImageFile { get; set; }   
        public TopicClass? AssignedTopic { get; set; }

    }
}
