using System.ComponentModel.DataAnnotations;

namespace K_assign.Models
{
    public class TopicClass
    {
        [Key]
        [Required(ErrorMessage ="Topic Name Is Required")]
        [Display(Name = "Topic ID")]
        public int? TopicID{ get; set;}

        [Required(ErrorMessage = "Topic Name Is Required")]
        [StringLength(100, ErrorMessage = "Topic Name Can't Exceed 100 charactes ")]
        [Display(Name = "Topic Name")]

        public string? TopicName { get; set;}
    }
}