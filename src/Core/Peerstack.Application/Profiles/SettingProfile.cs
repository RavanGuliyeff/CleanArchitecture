using AutoMapper;
using Peerstack.Application.Models.DTOs.Setting;
using Peerstack.Domain.Entities;

namespace Peerstack.Application.Profiles;

public class SettingProfile : Profile
{
    public SettingProfile()
    {
         CreateMap<Setting, GetSettingDto>();
         CreateMap<Setting, CreateSettingDto>();
         CreateMap<Setting, UpdateSettingDto>();
    }
}
