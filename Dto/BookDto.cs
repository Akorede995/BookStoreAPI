using System.ComponentModel.DataAnnotations;

namespace BookStoreAPI.Dto
{
    public class BookDto
    {
        [Required]
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public decimal Price { get; set; }
        public DateTime PublishedDate { get; set; }
    }
}
