using RequestSystem.Core.Enums;
using RequestSystem.Entity.Entities;

namespace RequestSystem.Repositories.Abstract
{
    public interface IRequestRepository : IGenericRepository<Request>
    {
        Task<IEnumerable<Request>> GetByStatusAsync(RequestStatus status);
        Task<IEnumerable<Request>> GetByDepartmentAsync(int departmentId);
    }
}