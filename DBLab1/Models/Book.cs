namespace DBLab1.Models
{
    public class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string? ISBN { get; set; }
        public int? Year { get; set; }
        public int? PublisherId { get; set; }
        public string? Publisher { get; set; }
        public string? Authors { get; set; }
    }
}
