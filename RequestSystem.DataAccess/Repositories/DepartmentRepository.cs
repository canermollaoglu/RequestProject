using RequestSystem.DataAccess.Context;
using RequestSystem.Entity.Entities;

namespace RequestSystem.DataAccess.Repositories
{
    public class DepartmentRepository : GenericRepository<Department>
    {
        public DepartmentRepository(AppDbContext context) : base(context)
        {
            
        }
    }
}