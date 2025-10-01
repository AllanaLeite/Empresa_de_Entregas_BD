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
    class DAOEndereco
    {
        public MySqlConnection conexao; //Conexão com o banco
        public string dados;
        public string comando;
        public int[] codigoEndereco;
        public string[] logradouro;
        public int[] numero;
        public string[] cidade;
        public string[] estado;
        public string[] pais;
        public string[] cep;

        public int i; //Contador global
        public int contador; //Conta quantos registros foram lidos
        public string msg; //Mensagem acumuladora para consultas

        //Construtor - conectar ao banco
        public DAOEndereco()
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

        //Método para inserir no banco
        public void Inserir(string logradouro, int numero, string cidade, string estado, string pais, string cep)
        {
            try
            {
                dados = $"('', '{logradouro}', '{numero}', '{cidade}', '{estado}', '{pais}', '{cep}')";
                comando = $"insert into endereco(codigoendereco, logradouro, numero, cidade, estado, pais, cep) values {dados}";
                MySqlCommand sql = new MySqlCommand(comando, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                Console.WriteLine($"Inserido com sucesso! {resultado}");
            }
            catch (Exception erro)
            {
                Console.WriteLine($"Algo deu errado!\n\n {erro}");
            }
        }//fim do inserir

        //Preencher vetores com os dados do banco
        public void PreencherVetor()
        {
            string query = "select * from endereco";
            codigoEndereco = new int[100];
            logradouro = new string[100];
            numero = new int[100];
            cidade = new string[100];
            estado = new string[100];
            pais = new string[100];
            cep = new string[100];

            for (i = 0; i < 100; i++)
            {
                codigoEndereco[i] = 0;
                logradouro[i] = "";
                numero[i] = 0;
                cidade[i] = "";
                estado[i] = "";
                pais[i] = "";
                cep[i] = "";
            }

            MySqlCommand coletar = new MySqlCommand(query, conexao);
            MySqlDataReader leitura = coletar.ExecuteReader();

            i = 0;
            contador = 0;
            while (leitura.Read())
            {
                codigoEndereco[i] = Convert.ToInt32(leitura["codigoendereco"]);
                logradouro[i] = leitura["logradouro"] + "";
                numero[i] = Convert.ToInt32(leitura["numero"]);
                cidade[i] = leitura["cidade"] + "";
                estado[i] = leitura["estado"] + "";
                pais[i] = leitura["pais"] + "";
                cep[i] = leitura["cep"] + "";

                i++;
                contador++;
            }

            leitura.Close();
        }//fim do preencher

        //Consultar todos os dados
        public string ConsultarTudo()
        {
            PreencherVetor();
            msg = "";
            for (i = 0; i < contador; i++)
            {
                msg += $"\nCódigo: {codigoEndereco[i]}" +
                       $"\nLogradouro: {logradouro[i]}" +
                       $"\nNúmero: {numero[i]}" +
                       $"\nCidade: {cidade[i]}" +
                       $"\nEstado: {estado[i]}" +
                       $"\nPaís: {pais[i]}" +
                       $"\nCEP: {cep[i]}\n";
            }
            return msg;
        }//fim consultar tudo

        //Consultar por código
        public string ConsultarPorCodigo(int codigo)
        {
            PreencherVetor();
            msg = "";
            for (i = 0; i < contador; i++)
            {
                if (this.codigoEndereco[i] == codigo)
                {
                    msg = $"\nCódigo: {codigoEndereco[i]}" +
                          $"\nLogradouro: {logradouro[i]}" +
                          $"\nNúmero: {numero[i]}" +
                          $"\nCidade: {cidade[i]}" +
                          $"\nEstado: {estado[i]}" +
                          $"\nPaís: {pais[i]}" +
                          $"\nCEP: {cep[i]}\n";
                    return msg;
                }
            }
            return "\n\nCódigo informado não foi encontrado!";
        }//fim consultar por código

        //Atualizar dados
        public string Atualizar(int codigo, string campo, string novoDado)
        {
            try
            {
                string query = $"update endereco set {campo} = '{novoDado}' where codigoendereco = '{codigo}'";
                MySqlCommand sql = new MySqlCommand(query, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return resultado + " dado atualizado com sucesso!";
            }
            catch (Exception erro)
            {
                return $"\nAlgo deu errado!\n\n {erro}";
            }
        }//fim atualizar

        //Deletar
        public string Deletar(int codigo)
        {
            try
            {
                string query = $"delete from endereco where codigoendereco = '{codigo}'";
                MySqlCommand sql = new MySqlCommand(query, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return resultado + " dado excluído!";
            }
            catch (Exception erro)
            {
                return $"Algo deu errado\n\n {erro}";
            }
        }//fim deletar
    }//fim da classe
}//fim do projeto
