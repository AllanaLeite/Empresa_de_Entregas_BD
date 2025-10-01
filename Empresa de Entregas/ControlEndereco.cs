using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmpresaDeEncomendas
{
    class ControlEndereco
    {
        private DAOEndereco dao;

        public ControlEndereco()
        {
            dao = new DAOEndereco();
        }//fim do construtor

        //Construtor que já insere direto
        public ControlEndereco(string logradouro, int numero, string cidade, string estado, string pais, string cep)
        {
            this.dao = new DAOEndereco();
            this.dao.Inserir(logradouro, numero, cidade, estado, pais, cep);
        }//fim do construtor

        //Imprimir todos os dados
        public void Imprimir()
        {
            this.dao = new DAOEndereco();
            Console.WriteLine(this.dao.ConsultarTudo());
        }//fim do imprimir

        //Consultar por código
        public void ConsultarPorCodigo()
        {
            this.dao = new DAOEndereco();
            Console.WriteLine("Informe o código do endereço que deseja buscar: ");
            int codigo = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(this.dao.ConsultarPorCodigo(codigo));
        }//fim consultar por código

        //Atualizar
        public void Atualizar()
        {
            this.dao = new DAOEndereco();

            Console.WriteLine("Escolha o campo que deseja atualizar: " +
                              "\n1. Logradouro" +
                              "\n2. Número" +
                              "\n3. Cidade" +
                              "\n4. Estado" +
                              "\n5. País" +
                              "\n6. CEP");
            int escolha = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Informe o código do endereço a ser atualizado: ");
            int codigo = Convert.ToInt32(Console.ReadLine());

            string campo = "";
            string novoDado = "";

            switch (escolha)
            {
                case 1:
                    campo = "logradouro";
                    Console.WriteLine("Informe o novo logradouro: ");
                    novoDado = Console.ReadLine();
                    break;
                case 2:
                    campo = "numero";
                    Console.WriteLine("Informe o novo número: ");
                    novoDado = Console.ReadLine();
                    break;
                case 3:
                    campo = "cidade";
                    Console.WriteLine("Informe a nova cidade: ");
                    novoDado = Console.ReadLine();
                    break;
                case 4:
                    campo = "estado";
                    Console.WriteLine("Informe o novo estado: ");
                    novoDado = Console.ReadLine();
                    break;
                case 5:
                    campo = "pais";
                    Console.WriteLine("Informe o novo país: ");
                    novoDado = Console.ReadLine();
                    break;
                case 6:
                    campo = "cep";
                    Console.WriteLine("Informe o novo CEP: ");
                    novoDado = Console.ReadLine();
                    break;
                default:
                    Console.WriteLine("Opção inválida!");
                    return;
            }

            Console.WriteLine(this.dao.Atualizar(codigo, campo, novoDado));
        }//fim atualizar

        //Excluir
        public void Excluir()
        {
            this.dao = new DAOEndereco();
            Console.WriteLine("Informe o código do endereço que deseja excluir: ");
            int codigo = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(this.dao.Deletar(codigo));
        }//fim excluir
    }//fim da classe
}//fim do projeto
