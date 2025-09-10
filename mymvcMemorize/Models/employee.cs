using System.ComponentModel.DataAnnotations;

namespace mymvcMemorize.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        public required string Name { get; set; }
        public string? Description { get; set; }
      
        public float Salary { get; set; }
    }
}
