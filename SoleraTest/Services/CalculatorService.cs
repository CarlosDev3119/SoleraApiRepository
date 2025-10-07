using System;
using SoleraTest.Services.IServices;

namespace SoleraTest.Services;

public class CalculatorService : ICalculatorService
{
    public double CalcularAreaCirculo(double radio)
    {
        return Math.PI * (radio * radio);
    }
}
