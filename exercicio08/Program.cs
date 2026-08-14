using System.Collections;

int input;
double total = 0;

ArrayList nums = new ArrayList();
do
{
    Console.WriteLine("Insira o prox numero (0 para sair)");
    input = Convert.ToInt32(Console.ReadLine());

    if (input != 0)
        nums.Add(input);


} while (input != 0);

if (nums.Count == 0)
    return;

int maior = nums.IndexOf(0);

foreach(int n in nums)
{
    if (n > maior)
        maior = n;
    total += n;
}

double media = total / nums.Count;

Console.WriteLine($"Soma: {total}\nMedia: {media:F2}\n Maior: {maior}");