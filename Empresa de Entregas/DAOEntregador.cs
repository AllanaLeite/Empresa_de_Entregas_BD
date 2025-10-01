using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data; //Import do MySQL
using MySql.Data.MySqlClient;

namespace EmpresaDeEncomendas
{
    class DAOEntregador
    {
        public MySqlConnection conexao;
        public string dados;
        public string comando;

        public int[] codigoEntregador;
        public string[] nome;
        public string[] telefone;
        public int[] codigoRoteiro;

        public int i;
        public int contador;
        public string msg;

        public DAOEntregador()
        {
            conexao = new MySqlConnection("server=localhost;DataBase=empresadeencomendas;Uid=root;Password=;Convert Zero DateTime=True");
            try
            {
                conexao.Open();
                Console.WriteLine("Conectado com sucesso!");
            }
            catch (Exception erro)
            {
                Console.WriteLine($"Algo deu errado!\n\n {erro}");
                conexao.Close();
            }
        }//fim do construtor

        public void Inserir(string nome, string telefone, int codigoRoteiro)
        {
            try
            {
                dados = $"('', '{nome}', '{telefone}', '{codigoRoteiro}')";
                comando = $"insert into entregador(codigoentregador, nome, telefone, codigoroteiro) values {dados}";
                MySqlCommand sql = new MySqlCommand(comando, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                Console.WriteLine($"Entregador inserido com sucesso! {resultado}");
            }
            catch (Exception erro)
            {
                Console.WriteLine($"Algo deu errado!\n\n {erro}");
            }
        }//fim do inserir

        public void PreencherVetor()
        {
            string query = "select * from entregador";
            codigoEntregador = new int[100];
            nome = new string[100];
            telefone = new string[100];
            codigoRoteiro = new int[100];

            for (i = 0; i < 100; i++)
            {
                codigoEntregador[i] = 0;
                nome[i] = "";
                telefone[i] = "";
                codigoRoteiro[i] = 0;
            }

            MySqlCommand coletar = new MySqlCommand(query, conexao);
            MySqlDataReader leitura = coletar.ExecuteReader();

            i = 0;
            contador = 0;

            while (leitura.Read())
            {
                codigoEntregador[i] = Convert.ToInt32(leitura["codigoentregador"]);
                nome[i] = leitura["nome"] + "";
                telefone[i] = leitura["telefone"] + "";
                codigoRoteiro[i] = Convert.ToInt32(leitura["codigoroteiro"]);

                i++;
                contador++;
            }

            leitura.Close();
        }//fim do preencher

        public string ConsultarTudo()
        {
            PreencherVetor();
            msg = "";
            for (i = 0; i < contador; i++)
            {
                msg += $"\nCódigo: {codigoEntregador[i]}" +
                       $"\nNome: {nome[i]}" +
                       $"\nTelefone: {telefone[i]}" +
                       $"\nCódigo Roteiro: {codigoRoteiro[i]}\n";
            }
            return msg;
        }//fim consultar tudo

        public string ConsultarPorCodigo(int codigo)
        {
            PreencherVetor();
            msg = "";
            for (i = 0; i < contador; i++)
            {
                if (this.codigoEntregador[i] == codigo)
                {
                    msg = $"\nCódigo: {codigoEntregador[i]}" +
                          $"\nNome: {nome[i]}" +
                          $"\nTelefone: {telefone[i]}" +
                          $"\nCódigo Roteiro: {codigoRoteiro[i]}\n";
                    return msg;
                }
            }
            return "\n\nCódigo informado não foi encontrado!";
        }//fim consultar por código

        public string Atualizar(int codigo, string campo, string novoDado)
        {
            try
            {
                string query = $"update entregador set {campo} = '{novoDado}' where codigoentregador = '{codigo}'";
                MySqlCommand sql = new MySqlCommand(query, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return resultado + " dado atualizado com sucesso!";
            }
            catch (Exception erro)
            {
                return $"\nAlgo deu errado!\n\n {erro}";
            }
        }//fim atualizar

        public string Deletar(int codigo)
        {
            try
            {
                string query = $"delete from entregador where codigoentregador = '{codigo}'";
                MySqlCommand sql = new MySqlCommand(query, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return resultado + " dado excluído!";
            }
            catch (Exception erro)
            {
                return $"Algo deu errado\n\n {erro}";
            }
        }//fim deletar
    }//fim classe
}//fim projeto
