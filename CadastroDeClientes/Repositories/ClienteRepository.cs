using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CadastroDeClientes.Entities;

namespace CadastroDeClientes.Repositories
{
    public class ClienteRepository
    {
       //Método para receber um objeto da classe Cliente e gravar os dados em um arquivo TXT

        public void Exportar(Cliente cliente)
        {

            //Criando / abrindo um arquivo para escrita
            var streamWriter = new StreamWriter("C:\\Windows\\Temp\\relatorio.txt", true);

       //Escrevendo os dados no arquivo
            streamWriter.WriteLine("******CLIENTE******");
            streamWriter.WriteLine(cliente.Id);
            streamWriter.WriteLine(cliente.Nome);
            streamWriter.WriteLine(cliente.Email);
            streamWriter.WriteLine(cliente.Telefone);
            streamWriter.WriteLine(cliente.DataHoraCadastro);
            streamWriter.WriteLine("--------------------------------------------------");
       //Fechando o arquivo
            streamWriter.Close();
        }
    }
}

