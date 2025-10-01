using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmpresaDeEncomendas
{
    class ControlRoteiro
    {
        private DAORoteiro dao;

        public ControlRoteiro()
        {
            dao = new DAORoteiro();
        }//fim do construtor

        //Construtor que já insere direto
        public ControlRoteiro(string descricao, string regiao, string diaDaSemana)
        {
            this.dao = new DAORoteiro();
            this.dao.Inserir(descricao, regiao, diaDaSemana);
        }//fim do construtor

        //Imprimir todos os roteiros
        public void Imprimir()
        {
            this.dao = new DAORoteiro();
            Console.WriteLine(this.dao.ConsultarTudo());
        }//fim do imprimir

        //Consultar por código
        public void ConsultarPorCodigo()
        {
            this.dao = new DAORoteiro();
            Console.WriteLine("Informe o código do roteiro que deseja buscar: ");
            int codigo = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(this.dao.ConsultarPorCodigo(codigo));
        }//fim consultar por código

        //Atualizar roteiro
        public void Atualizar()
        {
            this.dao = new DAORoteiro();

            Console.WriteLine("Escolha o campo que deseja atualizar: " +
                              "\n1. Descrição" +
                              "\n2. Região" +
                              "\n3. Dia da Semana");
            int escolha = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Informe o código do roteiro a ser atualizado: ");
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
                    campo = "regiao";
                    Console.WriteLine("Informe a nova região: ");
                    novoDado = Console.ReadLine();
                    break;
                case 3:
                    campo = "diadasemana";
                    Console.WriteLine("Informe o novo dia da semana: ");
                    novoDado = Console.ReadLine();
                    break;
                default:
                    Console.WriteLine("Opção inválida!");
                    return;
            }

            Console.WriteLine(this.dao.Atualizar(codigo, campo, novoDado));
        }//fim atualizar

        //Excluir roteiro
        public void Excluir()
        {
            this.dao = new DAORoteiro();
            Console.WriteLine("Informe o código do roteiro que deseja excluir: ");
            int codigo = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(this.dao.Deletar(codigo));
        }//fim excluir
    }//fim da classe
}//fim do projeto
