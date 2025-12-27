using System;
using AutoMapper;
using Domain;

namespace Application.Core;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<Activity, Activity>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());
    }

}
