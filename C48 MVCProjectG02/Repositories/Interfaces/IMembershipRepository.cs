using C48_MVCProjectG02.Entities;
using System.Linq.Expressions;

namespace C48_MVCProjectG02.Repositories.Interfaces
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default);
    }
}
