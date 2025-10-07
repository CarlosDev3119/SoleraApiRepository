using SoleraTest.Models;
using SoleraTest.Repository.IRepository;

namespace SoleraTest.Repository;

public class RegisterRepository : IRegisterRepository
{

    private readonly List<Register> _registers = new();
    private int _nextId = 1;

    public Register Add(Register register)
    {
        register.Id = _nextId++;
        _registers.Add(register);
        return register;
    }

    public List<Register> GetAll()
    {
        return _registers;
    }

    public Register GetById(int id)
    {
        return  _registers.FirstOrDefault(register => register.Id == id) ?? throw new KeyNotFoundException($"Register with id {id} not found.");
    }
}
