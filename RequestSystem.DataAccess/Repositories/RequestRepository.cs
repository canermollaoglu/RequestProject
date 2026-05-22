using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using RequestSystem.Core.Enums;
using RequestSystem.DataAccess.Context;
using RequestSystem.Entity.Entities;
using RequestSystem.Repositories.Abstract;

namespace RequestSystem.DataAccess.Repositories
{

    public class RequestRepository : GenericRepository<Request>, IRequestRepository
    {
        private readonly AppDbContext _context;
        private readonly DbSet<Request> _dbSet;
        public RequestRepository(AppDbContext context) : base(context)
        {
            _context = context;
            _dbSet = _context.Set<Request>();
        }

        public async Task<IEnumerable<Request>> GetByDepartmentAsync(int departmentId)
        {
            var requests = _dbSet.Where(r => r.DepartmentId == departmentId).ToListAsync();
            return await requests;
        }

        public async Task<IEnumerable<Request>> GetByStatusAsync(RequestStatus status)
        {
            var requests = _dbSet.Where(r => r.Status == status).ToListAsync();
            return await requests;
        }
    }
}