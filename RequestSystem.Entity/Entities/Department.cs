namespace RequestSystem.Entity.Entities
{
    public class Department : BaseEntity
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public ICollection<Request>? Requests { get; set; } = new List<Request>();
    }
}