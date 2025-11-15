using System.ComponentModel.DataAnnotations;

namespace Notes.Models
{
    public class Note
    {
        public int Id { get; set; }
        [Required]
        public  string Title { get; set; }
        public string? Description { get; set; }
        public int Priority { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
