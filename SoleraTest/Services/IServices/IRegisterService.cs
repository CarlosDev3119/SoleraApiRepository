using System;
using SoleraTest.Models;
using SoleraTest.Models.Dtos;

namespace SoleraTest.Services.IServices;

public interface IRegisterService
{
    RegisterCreateDto Add(RegisterCreateDto register);
    List<RegisterCreateDto> GetAll();
    RegisterDto GetById(int id);
}
