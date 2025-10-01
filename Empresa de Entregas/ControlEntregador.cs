using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmpresaDeEncomendas
{
    class ControlEntregador
    {
        private DAOEntregador dao;

        public ControlEntregador()
        {
            dao = new DAOEntregador();
        }

        public ControlEntregador(string nome, string telefone, int codigoRoteiro)
        {
            dao = new DAOEntregador();
            dao.Inserir(nome, telefone, codigoRoteiro);
        }

        public void Imprimir()
        {
            Console.WriteLine(dao.ConsultarTudo());
        }

        public void ConsultarPorCodigo()
        {
            Console.WriteLine("Informe o código do entregador: ");
            int codigo = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(dao.ConsultarPorCodigo(codigo));
        }

        public void Atualizar()
        {
            Console.WriteLine("Escolha o campo para atualizar:" +
                              "\n1. Nome\n2. Telefone\n3. Código Roteiro");
            int escolha = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Informe o código do entregador: ");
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
                    campo = "codigoRoteiro";
                    Console.WriteLine("Informe o novo código do roteiro: ");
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
            Console.WriteLine("Informe o código do entregador a excluir: ");
            int codigo = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(dao.Deletar(codigo));
        }
    }
}
