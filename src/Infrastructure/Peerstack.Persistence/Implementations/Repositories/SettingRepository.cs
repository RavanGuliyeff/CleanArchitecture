using Peerstack.Domain.Entities;
using Peerstack.Domain.Interfaces;
using Peerstack.Domain.Interfaces.Repositories.Generics;
using Peerstack.Persistence.Contexts;
using Peerstack.Persistence.Implementations.Generics;

namespace Peerstack.Persistence.Implementations.Repositories;

public class SettingRepository : AuditableRepository<Setting>, ISettingRepository
{
    public SettingRepository(AppDbContext context, ICurrentUserService currentUserService) : base(context, currentUserService)
    {
    }
}
