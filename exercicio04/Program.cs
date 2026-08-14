Console.WriteLine("Insira a idade: ");
int idade = Convert.ToInt32(Console.ReadLine());

string resultado = "";
if (idade <= 13)
    resultado = "Criança";
else if (idade <= 18)
    resultado = "Adolescente";
else if (idade <= 60)
    resultado = "Adulto";
else resultado = "idoso";


Console.WriteLine(resultado);