using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmpresaDeEncomendas
{
    class ControlCliente
    {
        private DAOCliente dao;

        public ControlCliente()
        {
            dao = new DAOCliente();
        }//fim do construtor

        //Construtor que já insere o cliente
        public ControlCliente(string nome, string telefone, long cpf, int codigoEndereco)
        {
            this.dao = new DAOCliente();
            this.dao.Inserir(nome, telefone, cpf, codigoEndereco);
        }//fim do construtor

        //Imprimir todos os clientes
        public void Imprimir()
        {
            this.dao = new DAOCliente();
            Console.WriteLine(this.dao.ConsultarTudo());
        }//fim do imprimir

        //Consultar cliente por código
        public void ConsultarPorCodigo()
        {
            this.dao = new DAOCliente();
            Console.WriteLine("Informe o código do cliente que deseja buscar: ");
            int codigo = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(this.dao.ConsultarPorCodigo(codigo));
        }//fim consultar por código

        //Atualizar cliente
        public void Atualizar()
        {
            this.dao = new DAOCliente();

            Console.WriteLine("Escolha o campo que deseja atualizar: " +
                              "\n1. Nome" +
                              "\n2. Telefone" +
                              "\n3. CPF" +
                              "\n4. Código Endereço");
            int escolha = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Informe o código do cliente a ser atualizado: ");
            int codigo = Convert.ToInt32(Console.ReadLine());

            string campo = "";
            string novoDado = "";

            switch (escolha)
            {
                case 1:
                    campo = "nome";
                    Console.WriteLine("Informe o novo nome: ");
                    novoDado = Console.ReadLine();
                    break;
                case 2:
                    campo = "telefone";
                    Console.WriteLine("Informe o novo telefone: ");
                    novoDado = Console.ReadLine();
                    break;
                case 3:
                    campo = "cpf";
                    Console.WriteLine("Informe o novo CPF: ");
                    novoDado = Console.ReadLine();
                    break;
                case 4:
                    campo = "codigoendereco";
                    Console.WriteLine("Informe o novo código de endereço: ");
                    novoDado = Console.ReadLine();
                    break;
                default:
                    Console.WriteLine("Opção inválida!");
                    return;
            }

            Console.WriteLine(this.dao.Atualizar(codigo, campo, novoDado));
        }//fim atualizar

        //Excluir cliente
        public void Excluir()
        {
            this.dao = new DAOCliente();
            Console.WriteLine("Informe o código do cliente que deseja excluir: ");
            int codigo = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(this.dao.Deletar(codigo));
        }//fim excluir
    }//fim da classe
}//fim do projeto
