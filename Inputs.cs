using System;

Console.WriteLine("Digite seu nome: ");
string nome = Console.ReadLine();

Console.WriteLine("Digite sua idade: ");
int idade = int.Parse(Console.ReadLine());

Console.WriteLine("Digite sua altura: ");
float altura = float.Parse(Console.ReadLine());

Console.WriteLine($"Olá, {nome}, sua idade é {idade} anos e sua altura é {altura}cm.");