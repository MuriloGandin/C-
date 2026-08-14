Console.WriteLine("Insira o número: ");
int n = Convert.ToInt32(Console.ReadLine());

for(int i = 0; i < 10; i++)
{
    Console.WriteLine(Convert.ToString(n * (i+1)));
}