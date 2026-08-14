Console.WriteLine("Insira o número: ");
int n = Convert.ToInt32(Console.ReadLine());

int atual = 0;
int anterior = 1;
int temp;

do
{
    Console.Write($"{atual} ");
    temp = atual;
    atual += anterior;
    anterior = temp;

} while(n > atual);