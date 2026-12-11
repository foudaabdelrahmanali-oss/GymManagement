using GymManagement.Contexts;
using GymManagement.Entities;
using GymManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagement.Repositories.Classes
{
    public class MemberShipReposatory : IMemberShipRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberShipReposatory(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default)
        {
           return await _dbContext.MemberShips.AnyAsync(predicate, ct);
        }
    }
}
