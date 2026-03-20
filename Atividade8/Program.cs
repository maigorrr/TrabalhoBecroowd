int[] n;
int x = 100;
n = new int[x];
int maior = 0;

for  (int i = 0; i < x; i++)
{
    n[i] = int.Parse(Console.ReadLine());
    if (n[i] > maior)
    {
        maior = n[i];
    }
}
for (int i = 0; i < x; i++)
{
    if (n[i] == maior)
    {
        Console.WriteLine($"{maior}");
        Console.WriteLine($"{i + 1}");
    }
}