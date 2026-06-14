using System.Collections.Generic;

List<int> notas = new List<int>();
Console.Write("Digite 4 notas: ");
for (int i = 0; i < 4; i++)
{
    int nota = Convert.ToInt32(Console.ReadLine());
    notas.Add(nota);
}
Console.Write("Média: " + notas.Average());