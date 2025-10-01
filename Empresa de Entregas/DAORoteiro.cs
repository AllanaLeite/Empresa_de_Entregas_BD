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
    class DAORoteiro
    {
        public MySqlConnection conexao;
        public string dados;
        public string comando;

        public int[] codigoRoteiro;
        public string[] descricao;
        public string[] regiao;
        public string[] diaDaSemana;

        public int i;
        public int contador;
        public string msg;

        public DAORoteiro()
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

        public void Inserir(string descricao, string regiao, string diaDaSemana)
        {
            try
            {
                dados = $"('', '{descricao}', '{regiao}', '{diaDaSemana}')";
                comando = $"insert into roteiro(codigoroteiro, descricao, regiao, diadasemana) values {dados}";
                MySqlCommand sql = new MySqlCommand(comando, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                Console.WriteLine($"Roteiro inserido com sucesso! {resultado}");
            }
            catch (Exception erro)
            {
                Console.WriteLine($"Algo deu errado!\n\n {erro}");
            }
        }//fim do inserir

        public void PreencherVetor()
        {
            string query = "select * from roteiro";
            codigoRoteiro = new int[100];
            descricao = new string[100];
            regiao = new string[100];
            diaDaSemana = new string[100];

            for (i = 0; i < 100; i++)
            {
                codigoRoteiro[i] = 0;
                descricao[i] = "";
                regiao[i] = "";
                diaDaSemana[i] = "";
            }

            MySqlCommand coletar = new MySqlCommand(query, conexao);
            MySqlDataReader leitura = coletar.ExecuteReader();

            i = 0;
            contador = 0;

            while (leitura.Read())
            {
                codigoRoteiro[i] = Convert.ToInt32(leitura["codigoroteiro"]);
                descricao[i] = leitura["descricao"] + "";
                regiao[i] = leitura["regiao"] + "";
                diaDaSemana[i] = leitura["diadasemana"] + "";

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
                msg += $"\nCódigo: {codigoRoteiro[i]}" +
                       $"\nDescrição: {descricao[i]}" +
                       $"\nRegião: {regiao[i]}" +
                       $"\nDia da Semana: {diaDaSemana[i]}\n";
            }
            return msg;
        }//fim consultar tudo

        public string ConsultarPorCodigo(int codigo)
        {
            PreencherVetor();
            msg = "";
            for (i = 0; i < contador; i++)
            {
                if (this.codigoRoteiro[i] == codigo)
                {
                    msg = $"\nCódigo: {codigoRoteiro[i]}" +
                          $"\nDescrição: {descricao[i]}" +
                          $"\nRegião: {regiao[i]}" +
                          $"\nDia da Semana: {diaDaSemana[i]}\n";
                    return msg;
                }
            }
            return "\n\nCódigo informado não foi encontrado!";
        }//fim consultar por código

        public string Atualizar(int codigo, string campo, string novoDado)
        {
            try
            {
                string query = $"update roteiro set {campo} = '{novoDado}' where codigoroteiro = '{codigo}'";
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
                string query = $"delete from roteiro where codigoroteiro = '{codigo}'";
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
