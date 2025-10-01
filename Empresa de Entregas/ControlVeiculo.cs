using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmpresaDeEncomendas
{
    class ControlVeiculo
    {
        private DAOVeiculo dao;

        public ControlVeiculo()
        {
            dao = new DAOVeiculo();
        }

        public ControlVeiculo(string modelo, string cor, string tipo, int codigoEntregador)
        {
            dao = new DAOVeiculo();
            dao.Inserir(modelo, cor, tipo, codigoEntregador);
        }

        public void Imprimir()
        {
            Console.WriteLine(dao.ConsultarTudo());
        }

        public void ConsultarPorCodigo()
        {
            Console.WriteLine("Informe o código do veículo: ");
            int codigo = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(dao.ConsultarPorCodigo(codigo));
        }

        public void Atualizar()
        {
            Console.WriteLine("Escolha o campo para atualizar:" +
                              "\n1. Modelo\n2. Cor\n3. Tipo\n4. Código Entregador");
            int escolha = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Informe o código do veículo: ");
            int codigo = Convert.ToInt32(Console.ReadLine());

            string campo = "";
            string novoDado = "";

            switch (escolha)
            {
                case 1:
                    campo = "modelo";
                    Console.WriteLine("Informe o novo modelo: ");
                    novoDado = Console.ReadLine();
                    break;
                case 2:
                    campo = "cor";
                    Console.WriteLine("Informe a nova cor: ");
                    novoDado = Console.ReadLine();
                    break;
                case 3:
                    campo = "tipo";
                    Console.WriteLine("Informe o novo tipo: ");
                    novoDado = Console.ReadLine();
                    break;
                case 4:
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
            Console.WriteLine("Informe o código do veículo a excluir: ");
            int codigo = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(dao.Deletar(codigo));
        }
    }
}


