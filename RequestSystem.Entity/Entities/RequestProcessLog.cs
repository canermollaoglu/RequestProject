using RequestSystem.Core.Enums;

namespace RequestSystem.Entity.Entities
{
    public class RequestProcessLog : BaseEntity
    {
        public int RequestId { get; set; }
        public Request? Request { get; set; }
        public string? Description { get; set; }
        public RequestStatus OldStatus { get; set; }
        public RequestStatus NewStatus { get; set; }
    }
}