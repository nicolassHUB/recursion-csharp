using System;

class Recursividade
{
    private int num { get; set; }
    private int[] v { get; set; }

    public Recursividade(int Num, int[] V)
    {
        this.num = Num;
        this.v = V;
    }

    // ATIVIDADE 1 - Fatorial
    public static int Atividade_1(Recursividade numero, int index)
    {
        if (index > numero.num)
        {
            return 1;
        }
        return index * Atividade_1(numero, index + 1);
    }

    // ATIVIDADE 3 - Soma dos elementos do vetor
    public static int Atividade_3(int[] v, int index)
    {
        if (index >= v.Length)
        {
            return 0;
        }
        return v[index] + Atividade_3(v, index + 1);
    }

    // ATIVIDADE 5 - Potência (x^n)
    public static int Atividade_5(int x, int n)
    {
        if (n == 0)
        {
            return 1;
        }
        return x * Atividade_5(x, n - 1);
    }

    // Método para mostrar resultados
    public void Mostrar()
    {
        Console.WriteLine("==== ATIVIDADE 01 ====");
        Console.WriteLine("Crie um método recursivo que receba um número inteiro positivo n e retorne o valor de n!. Considere que 0! = 1.");
        int resultado1 = Atividade_1(this, 1);
        Console.WriteLine("Resultado: " + resultado1);

        Console.WriteLine("\n==== ATIVIDADE 03 ====");
        Console.WriteLine("Crie um método recursivo que receba um vetor de inteiros e retorne a soma de todos os seus elementos.");
        int resultado3 = Atividade_3(this.v, 0);
        Console.WriteLine("Resultado: " + resultado3);

        Console.WriteLine("\n==== ATIVIDADE 05 ====");
        Console.WriteLine("Crie um método recursivo que calcule x^n, onde x é um número inteiro e n é um inteiro não negativo.");
        int resultado5 = Atividade_5(2, this.num); // exemplo: 2^n
        Console.WriteLine("Resultado: " + resultado5);
    }
}

public class HelloWorld
{
    public static void Main(string[] args)
    {
        int[] vetor = { 1, 2, 3, 4 };

        Recursividade atv = new Recursividade(4, vetor);
        atv.Mostrar();
    }
}
