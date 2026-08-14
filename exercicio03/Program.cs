Console.WriteLine("Insira o n1: ");
int n1 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Insira o n2: ");
int n2 = Convert.ToInt32(Console.ReadLine());

if (n1 > n2)
    Console.WriteLine(n1);
else if (n1 < n2)
    Console.WriteLine(n2);
else
    Console.WriteLine("Iguais");