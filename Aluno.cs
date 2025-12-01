using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Senai_EAD_2811.obj
{
    public class Aluno
{
    public string Nome { get; set; }
    public double Nota1 { get; set; }
    public double Nota2 { get; set; }

    public double CalcularMedia()
    {
        return (Nota1 + Nota2) / 2;
    }

    public string VerificarSituacao()
    {
        double media = CalcularMedia();

        if (media >= 7)
            return "Aprovado";
        else if (media >= 5)
            return "Recuperação";
        else
            return "Reprovado";
    }
}

}