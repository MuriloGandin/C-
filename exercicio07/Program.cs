string input; 
string senha = "admin123";

while (true)
{
    Console.WriteLine("Insira a senha: ");
    input = Console.ReadLine();
    
    if (string.Compare(input, senha) == 0)
    {
        Console.WriteLine("Acesso permitido");
        return;
    }
    
    Console.WriteLine("Acesso negado!");
}