using System;
using AutoMapper;
using SoleraTest.Models;
using SoleraTest.Models.Dtos;

namespace SoleraTest.Mapping;

public class RegisterProfile : Profile
{

    public RegisterProfile()
    {
        CreateMap<Register, RegisterDto>().ReverseMap();
        CreateMap<Register, RegisterCreateDto>().ReverseMap();
    }

}
