Console.Write("Digite a nota: ");
int numero1 = Convert.ToInt32(Console.ReadLine());

if (numero1 >= 70)
{
    Console.Write("Aprovado.");
}
else if (numero1 >= 50)
{
    Console.Write("Em recuperação.");
}
else
{
    Console.Write("Reprovado.");
}