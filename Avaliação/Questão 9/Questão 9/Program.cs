// See https://aka.ms/new-console-template for more information
string[] nomes = {"Renanda", "Maria Eduarda", "Samuel", "Sarah", "Diego" };
bool encontrou = false;

Console.WriteLine("Digite um nome para buscar: ");
string nomeBuscar = Console.ReadLine();

for (int i = 0; i < nomes.Length; i++)
{
    if (nomes[i] == nomeBuscar)
    {
        encontrou = true; 
        break;
    }
}
if (encontrou)
{
    Console.WriteLine($"O nome {nomeBuscar} foi encontrado no programa.");
}
else
{
    Console.WriteLine($"O nome {nomeBuscar} não está no programa.");
}