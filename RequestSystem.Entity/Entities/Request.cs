using RequestSystem.Core.Enums;

namespace RequestSystem.Entity.Entities
{
    public class Request: BaseEntity
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Disctict { get; set; }
        public string? Neighborhood { get; set; }
        public string? Address { get; set; }
        public Citizen? Citizen { get; set; }
        public int CitizenId { get; set; }
        public RequestStatus Status { get; set; }
        public Department? Department { get; set; }
        public int DepartmentId { get; set; }

    }
}