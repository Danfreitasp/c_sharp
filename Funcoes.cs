using System;
class Program
{
    static int Somar(int a, int b)
    {
        return a + b;
    }

    static void Main()
    {
        Console.Write("Digite o primeiro número: ");
        int num1 = int.Parse(Console.ReadLine());

        Console.Write("Digite o segundo número: ");
        int num2 = int.Parse(Console.ReadLine());

        Console.WriteLine($"Resultado da soma: {Somar(num1, num2)}");
    }
}