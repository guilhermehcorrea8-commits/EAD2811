using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Senai_EAD_2811.obj
{
    public class Operaçoes
{
    public string NumeroConta { get; set; }
    public double Saldo { get; private set; }

    public void Depositar(double valor)
    {
        Saldo += valor;
        Console.WriteLine($"Depósito realizado: R$ {valor}");
    }

    public void Sacar(double valor)
    {
        if (valor <= Saldo)
        {
            Saldo -= valor;
            Console.WriteLine($"Saque realizado: R$ {valor}");
        }
        else
        {
            Console.WriteLine("Saque não permitido! Saldo insuficiente.");
        }
    }

    public void ExibirSaldo()
    {
        Console.WriteLine($"Saldo atual: R$ {Saldo}");
    }
}

}