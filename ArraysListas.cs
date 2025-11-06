using System.Collections.Generic;
int[] numeros = { 1, 2, 3, 4, 5, 6 };
for (int i = 0; i < numeros.Length; i++)
{
    Console.WriteLine(numeros[i]);
}

List<string> nomes = new List<string>();
nomes.Add("Ana");
nomes.Add("Daniel");
Console.WriteLine(nomes.Count);
for (int i = 0; i < nomes.Count; i++)
{
    Console.WriteLine(nomes[i]);
}