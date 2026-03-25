namespace CrudApp.Models.Entities
{
    public class Employee
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Email { get; set; }
        public string? Phone { get; set; } //nullable allow null
        public decimal Salary { get; set; }

    }
}
