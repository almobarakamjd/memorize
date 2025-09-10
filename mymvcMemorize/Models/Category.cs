namespace mymvcMemorize.Models
{
    public class Category
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; } // Add this property to fix the error  
    }
}
