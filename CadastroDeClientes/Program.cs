//Sistema para cadastro de clientes simples em C#

using CadastroDeClientes.Entities;
using CadastroDeClientes.Repositories;

Console.WriteLine("\n SISTEMA DE CADASTRO DE CLIENTES:\n");
Console.WriteLine("Entre com od dados do cliente:\n");

//Criando um objeto da classe Cliente
var cliente = new Cliente();

Console.Write("Informe o nome do cliente.....:");
cliente.Nome = Console.ReadLine() ?? string.Empty;
Console.Write("Informe o email..............:");
cliente.Email = Console.ReadLine() ?? string.Empty;
Console.Write("Informe o telefone...........:");
cliente.Telefone = Console.ReadLine() ?? string.Empty;

//Imprimido os dados do cliente

Console.WriteLine("\nDados do cliente:");
Console.WriteLine($"Id do cliente.............: {cliente.Id}");
Console.WriteLine($"Nome......................: {cliente.Nome}");
Console.WriteLine($"Email.....................: {cliente.Email}");
Console.WriteLine($"Telefone..................: {cliente.Telefone}");
Console.WriteLine($"Data e Hora de cadastro...: {cliente.DataHoraCadastro}");

//Gravando o cliente em um arquivo TXT
var clienteRepository = new ClienteRepository();
clienteRepository.Exportar(cliente);

//Pausar o prompt
Console.ReadKey();
