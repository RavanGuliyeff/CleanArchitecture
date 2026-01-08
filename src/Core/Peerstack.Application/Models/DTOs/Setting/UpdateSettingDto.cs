using Peerstack.Application.Models.DTOs.Common;

namespace Peerstack.Application.Models.DTOs.Setting;

public record UpdateSettingDto(
    Guid Id,
    string Key,
    string Value
) : BaseDto(Id);