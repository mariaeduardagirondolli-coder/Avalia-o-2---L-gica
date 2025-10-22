// See https://aka.ms/new-console-template for more information
int voto = -1;
int a = 0, b = 0, c = 0, nulo = 0;

while(voto!= 0)
{
    Console.WriteLine("Digite 1(A), 2(B), 3(C), 4(nulo) ou 0 para encerrar: ");
    voto = int.Parse(Console.ReadLine());   
    switch(voto)
    {
        case 1:
            a++;
        break;
        
        case 2:
            b++;
        break;

        case 3:
            c++;
        break;
    }
}
Console.WriteLine($"A:{a} B:{b} C:{c} Nulos:{nulo}");
