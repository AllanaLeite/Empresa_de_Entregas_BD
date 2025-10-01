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
    class DAOCliente
    {
        public MySqlConnection conexao;
        public string dados;
        public string comando;

        public int[] codigoCliente;
        public string[] nome;
        public string[] telefone;
        public long[] cpf;
        public int[] codigoEndereco;

        public int i;
        public int contador;
        public string msg;

        public DAOCliente()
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

        public void Inserir(string nome, string telefone, long cpf, int codigoEndereco)
        {
            try
            {
                dados = $"('', '{nome}', '{telefone}', '{cpf}', '{codigoEndereco}')";
                comando = $"insert into cliente(codigocliente, nome, telefone, cpf, codigoendereco) values {dados}";
                MySqlCommand sql = new MySqlCommand(comando, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                Console.WriteLine($"Cliente inserido com sucesso! {resultado}");
            }
            catch (Exception erro)
            {
                Console.WriteLine($"Algo deu errado!\n\n {erro}");
            }
        }//fim do inserir

        public void PreencherVetor()
        {
            string query = "select * from cliente";
            codigoCliente = new int[100];
            nome = new string[100];
            telefone = new string[100];
            cpf = new long[100];
            codigoEndereco = new int[100];

            for (i = 0; i < 100; i++)
            {
                codigoCliente[i] = 0;
                nome[i] = "";
                telefone[i] = "";
                cpf[i] = 0;
                codigoEndereco[i] = 0;
            }

            MySqlCommand coletar = new MySqlCommand(query, conexao);
            MySqlDataReader leitura = coletar.ExecuteReader();

            i = 0;
            contador = 0;

            while (leitura.Read())
            {
                codigoCliente[i] = Convert.ToInt32(leitura["codigocliente"]);
                nome[i] = leitura["nome"] + "";
                telefone[i] = leitura["telefone"] + "";
                cpf[i] = Convert.ToInt64(leitura["cpf"]);
                codigoEndereco[i] = Convert.ToInt32(leitura["codigoendereco"]);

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
                msg += $"\nCódigo: {codigoCliente[i]}" +
                       $"\nNome: {nome[i]}" +
                       $"\nTelefone: {telefone[i]}" +
                       $"\nCPF: {cpf[i]}" +
                       $"\nCódigo Endereço: {codigoEndereco[i]}\n";
            }
            return msg;
        }//fim consultar tudo

        public string ConsultarPorCodigo(int codigo)
        {
            PreencherVetor();
            msg = "";
            for (i = 0; i < contador; i++)
            {
                if (this.codigoCliente[i] == codigo)
                {
                    msg = $"\nCódigo: {codigoCliente[i]}" +
                          $"\nNome: {nome[i]}" +
                          $"\nTelefone: {telefone[i]}" +
                          $"\nCPF: {cpf[i]}" +
                          $"\nCódigo Endereço: {codigoEndereco[i]}\n";
                    return msg;
                }
            }
            return "\n\nCódigo informado não foi encontrado!";
        }//fim consultar por código

        public string Atualizar(int codigo, string campo, string novoDado)
        {
            try
            {
                string query = $"update cliente set {campo} = '{novoDado}' where codigocliente = '{codigo}'";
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
                string query = $"delete from cliente where codigocliente = '{codigo}'";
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
