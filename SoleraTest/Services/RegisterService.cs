using System;
using AutoMapper;
using SoleraTest.Models;
using SoleraTest.Models.Dtos;
using SoleraTest.Repository.IRepository;
using SoleraTest.Services.IServices;

namespace SoleraTest.Services;

public class RegisterService : IRegisterService
{
    private readonly IRegisterRepository _repository;
    private readonly ICalculatorService _calculator;
    private readonly IMapper _mapper;

    public RegisterService(IRegisterRepository repository, IMapper mapper, ICalculatorService calculator)
    {
        _repository = repository;
        _mapper = mapper;
        _calculator = calculator;
    }
 
    public RegisterCreateDto Add(RegisterCreateDto register)
    {
        var model = _mapper.Map<Register>(register);
        model.Value = _calculator.CalcularAreaCirculo(model.Value);
        var saved = _repository.Add(model);

        return _mapper.Map<RegisterCreateDto>(saved);
    }

    public List<RegisterCreateDto> GetAll()
    {
        var all = _repository.GetAll();
        return _mapper.Map<List<RegisterCreateDto>>(all);
    }

    public RegisterDto GetById(int id)
    {
        return _mapper.Map<RegisterDto>(_repository.GetById(id));
    }
}
