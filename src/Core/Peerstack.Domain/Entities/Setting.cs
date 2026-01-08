using Peerstack.Domain.Entities.Common;

namespace Peerstack.Domain.Entities;

public class Setting : BaseAuditableEntity
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}

