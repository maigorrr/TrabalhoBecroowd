using System.ComponentModel.Design;

int n = int.Parse(Console.ReadLine());

for (int i = 0; i < n; i++)
{
    int x = int.Parse(Console.ReadLine());
    if (x == 0)
    {
        Console.WriteLine("NULL");
    }
    else if (x % 2 == 0)
    {
        Console.Write("EVEN ");
        if (x > 0)
        {
            Console.WriteLine("POSITIVE");

        }
        else
        {
            Console.WriteLine("NEGATIVE");
        }
    }
    else if (x % 2 == 1)
    {
        Console.Write("ODD ");
        if (x > 0)
        {
            Console.WriteLine("POSITIVE");
        }
        else
        {
            Console.WriteLine("NEGATIVE");
        }

    }
}