using System.ComponentModel.DataAnnotations;

namespace MVC_EXAM_16.Models
{
    public class Team:BaseEntity
    {
        [Required]

        public string Image { get; set; }
        [Required]
        [MaxLength(25)]
        public string Name { get; set; }
        [Required]
        [MaxLength(40)]
        public string Job { get; set; }
        [Required]
        [MaxLength(300)]
        public string Description { get; set; }
    }
}
