class Cliente
{
    public string Nome { get; set; }
    public string Email { get; set; }
    public string Telefone { get; set; }
}
class Program
{
    static void Main()
    {
        Cliente cliente = new Cliente();

        Console.Write("Digite o nome: ");
        cliente.Nome = Console.ReadLine();

        Console.Write("Digite o email: ");
        cliente.Email = Console.ReadLine();

        Console.Write("Digite o telefone: ");
        cliente.Telefone = Console.ReadLine();

        Console.WriteLine("Dados do cliente:");
        Console.WriteLine("Nome: " + cliente.Nome);
        Console.WriteLine("Email: " + cliente.Email);
        Console.WriteLine("Telefone: " + cliente.Telefone);
    }
}