﻿using System;
using Senai_EAD_2811.obj;

class Program
{
    static void Main(string[] args)
    {
        // 1 — Pessoa
        Pessoa p = new Pessoa();
        p.Nome = "João";
        p.Idade = 30;
        p.ExibirDados();

        Console.WriteLine("--------------------------------");

        // 2 — Conta Bancária
        Operaçoes conta = new Operaçoes();
        conta.NumeroConta = "12345-6";
        conta.Depositar(500);
        conta.Sacar(200);
        conta.ExibirSaldo();

        Console.WriteLine("--------------------------------");

        // 3 — Calculadora
        Calculadora calc = new Calculadora();
        Console.WriteLine("Soma: " + calc.Somar(10, 5));
        Console.WriteLine("Subtração: " + calc.Subtrair(10, 5));
        Console.WriteLine("Multiplicação: " + calc.Multiplicar(10, 5));
        Console.WriteLine("Divisão: " + calc.Dividir(10, 5));

        Console.WriteLine("--------------------------------");

        // 4 — Produto
        Produto produto = new Produto("Mouse", 50.0, 3);
        Console.WriteLine($"Total do Produto: R$ {produto.CalcularTotal()}");

        Console.WriteLine("--------------------------------");

        // 5 — Aluno
        Aluno aluno = new Aluno();
        aluno.Nome = "Maria";
        aluno.Nota1 = 8.0;
        aluno.Nota2 = 6.0;

        Console.WriteLine($"Aluno: {aluno.Nome}");
        Console.WriteLine($"Média: {aluno.CalcularMedia()}");
        Console.WriteLine($"Situação: {aluno.VerificarSituacao()}");
    }
}