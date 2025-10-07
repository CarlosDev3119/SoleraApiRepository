using System;
using SoleraTest.Models;

namespace SoleraTest.Repository.IRepository;

public interface IRegisterRepository
{

    Register Add(Register register);
    List<Register> GetAll();
    Register GetById(int id);

}
