using System.ComponentModel.DataAnnotations;

namespace BokhandelDbHexeMortem.Models
{
    public class Book
    {
        [Key]
        public string ISBN13 { get; set; }
        public string Title { get; set; }
        public string Language { get; set; }
        public int Pages { get; set; }
        public decimal Price { get; set; }
        public DateTime ReleaseDate { get; set; }
        public int AuthorId { get; set; }
        public int PublisherId { get; set; }
    }
}
