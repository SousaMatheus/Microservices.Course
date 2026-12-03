using Mapster;
using PlatformService.DTOs;
using PlatformService.Models;

namespace PlatformService.Mappers;

public class PlatformMapper : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Platform, PlatFormReadDTO>();
        config.NewConfig<PlatformCreateDTO, Platform>();
    }
}