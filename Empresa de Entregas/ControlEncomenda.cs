using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmpresaDeEncomendas
{
    class ControlEncomenda
    {
        private DAOEncomenda dao;

        public ControlEncomenda()
        {
            dao = new DAOEncomenda();
        }

        public ControlEncomenda(string descricao, DateTime dataSaida, DateTime dataChegada, int codigoCliente, int codigoEntregador)
        {
            dao = new DAOEncomenda();
            dao.Inserir(descricao, dataSaida, dataChegada, codigoCliente, codigoEntregador);
        }

        public void Imprimir()
        {
            Console.WriteLine(dao.ConsultarTudo());
        }

        public void ConsultarPorCodigo()
        {
            Console.WriteLine("Informe o código da encomenda: ");
            int codigo = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(dao.ConsultarPorCodigo(codigo));
        }

        public void Atualizar()
        {
            Console.WriteLine("Escolha o campo para atualizar:" +
                              "\n1. Descrição\n2. Data Saída\n3. Data Chegada\n4. Código Cliente\n5. Código Entregador");
            int escolha = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Informe o código da encomenda: ");
            int codigo = Convert.ToInt32(Console.ReadLine());

            string campo = "";
            string novoDado = "";

            switch (escolha)
            {
                case 1:
                    campo = "descricao";
                    Console.WriteLine("Informe a nova descrição: ");
                    novoDado = Console.ReadLine();
                    break;
                case 2:
                    campo = "datasaida";
                    Console.WriteLine("Informe a nova data de saída (yyyy-MM-dd): ");
                    novoDado = Console.ReadLine();
                    break;
                case 3:
                    campo = "datachegada";
                    Console.WriteLine("Informe a nova data de chegada (yyyy-MM-dd): ");
                    novoDado = Console.ReadLine();
                    break;
                case 4:
                    campo = "codigocliente";
                    Console.WriteLine("Informe o novo código do cliente: ");
                    novoDado = Console.ReadLine();
                    break;
                case 5:
                    campo = "codigoentregador";
                    Console.WriteLine("Informe o novo código do entregador: ");
                    novoDado = Console.ReadLine();
                    break;
                default:
                    Console.WriteLine("Opção inválida!");
                    return;
            }

            Console.WriteLine(dao.Atualizar(codigo, campo, novoDado));
        }

        public void Excluir()
        {
            Console.WriteLine("Informe o código da encomenda a excluir: ");
            int codigo = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(dao.Deletar(codigo));
        }
    }
}
