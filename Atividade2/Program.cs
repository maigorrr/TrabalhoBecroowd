using System.Runtime.Serialization;

int x = int.Parse(Console.ReadLine());
int y = int.Parse(Console.ReadLine());
int soma = 0;
int menor = Math.Min(x, y);
int maior = Math.Max(x, y);

for  (int i = menor+1; i < maior; i++)
{
    if (i % 2 == 1)
    {
       soma += i;
    }
}
Console.WriteLine(soma);