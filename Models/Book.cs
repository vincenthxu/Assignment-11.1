using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class Book
    {
        [Key]
        public long ISBN { get; set; }
        public string? Title { get; set; }
        public string? Author { get; set; }
        public string? Description { get; set; }
    }
}
