var valores = new []
{
    (Nome: "Dolar", Valor: 5.17), 
    (Nome: "Euro", Valor: 6.14), 
    (Nome: "Peso", Valor: 0.05)
};
Console.WriteLine("Insira o valor em reais: ");
double reais = Convert.ToDouble(Console.ReadLine());

foreach(var conv in valores)
{
    Console.WriteLine($"{conv.Nome} - {conv.Valor * reais}");
}
