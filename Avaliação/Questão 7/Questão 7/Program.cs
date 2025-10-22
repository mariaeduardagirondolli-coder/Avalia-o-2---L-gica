// See https://aka.ms/new-console-template for more information
Console.WriteLine("Digite o número inicial: ");
int primeiroNumero = int.Parse(Console.ReadLine());

Console.WriteLine("Digite o número final: ");
int ultimoNumero = int.Parse(Console.ReadLine());

for (int i = primeiroNumero; i <= ultimoNumero; i++)
{
    Console.WriteLine($"\nTabuada do {i}: ");
    for(int j = 1; j <= 10; j++)
    {
        Console.WriteLine($"{i} x {j} = {i * j}");
    }

}
