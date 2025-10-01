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
    class DAOVeiculo
    {
        public MySqlConnection conexao;
        public string dados;
        public string comando;
        public int[] codigoVeiculo;
        public string[] modelo;
        public string[] cor;
        public string[] tipo;
        public int[] codigoEntregador;

        public int i;
        public int contador;
        public string msg;

        public DAOVeiculo()
        {
            conexao = new MySqlConnection("server=localhost;DataBase=empresadeencomendas;Uid=root;Password=;Convert Zero DateTime=True");
            try
            {
                conexao.Open();
                Console.WriteLine("Conectado com sucesso ao Veículo!");
            }
            catch (Exception erro)
            {
                Console.WriteLine($"Erro: {erro}");
                conexao.Close();
            }
        }

        public void Inserir(string modelo, string cor, string tipo, int codigoEntregador)
        {
            try
            {
                dados = $"('', '{modelo}', '{cor}', '{tipo}', '{codigoEntregador}')";
                comando = $"insert into veiculo(codigoveiculo, modelo, cor, tipo, codigoentregador) values {dados}";
                MySqlCommand sql = new MySqlCommand(comando, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                Console.WriteLine($"Veículo inserido com sucesso! {resultado}");
            }
            catch (Exception erro)
            {
                Console.WriteLine($"Erro ao inserir veículo: {erro}");
            }
        }

        public void PreencherVetor()
        {
            string query = "select * from veiculo";
            codigoVeiculo = new int[100];
            modelo = new string[100];
            cor = new string[100];
            tipo = new string[100];
            codigoEntregador = new int[100];

            for (i = 0; i < 100; i++)
            {
                codigoVeiculo[i] = 0;
                modelo[i] = "";
                cor[i] = "";
                tipo[i] = "";
                codigoEntregador[i] = 0;
            }

            MySqlCommand coletar = new MySqlCommand(query, conexao);
            MySqlDataReader leitura = coletar.ExecuteReader();

            i = 0;
            contador = 0;
            while (leitura.Read())
            {
                codigoVeiculo[i] = Convert.ToInt32(leitura["codigoveiculo"]);
                modelo[i] = leitura["modelo"] + "";
                cor[i] = leitura["cor"] + "";
                tipo[i] = leitura["tipo"] + "";
                codigoEntregador[i] = Convert.ToInt32(leitura["codigoentregador"]);
                i++;
                contador++;
            }
            leitura.Close();
        }

        public string ConsultarTudo()
        {
            PreencherVetor();
            msg = "";
            for (i = 0; i < contador; i++)
            {
                msg += $"\nCódigo: {codigoVeiculo[i]}" +
                       $"\nModelo: {modelo[i]}" +
                       $"\nCor: {cor[i]}" +
                       $"\nTipo: {tipo[i]}" +
                       $"\nCódigo Entregador: {codigoEntregador[i]}\n";
            }
            return msg;
        }

        public string ConsultarPorCodigo(int codigo)
        {
            PreencherVetor();
            msg = "";
            for (i = 0; i < contador; i++)
            {
                if (codigoVeiculo[i] == codigo)
                {
                    msg = $"\nCódigo: {codigoVeiculo[i]}" +
                          $"\nModelo: {modelo[i]}" +
                          $"\nCor: {cor[i]}" +
                          $"\nTipo: {tipo[i]}" +
                          $"\nCódigo Entregador: {codigoEntregador[i]}\n";
                    return msg;
                }
            }
            return "\nCódigo não encontrado!";
        }

        public string Atualizar(int codigo, string campo, string novoDado)
        {
            try
            {
                string query = $"update veiculo set {campo} = '{novoDado}' where codigoveiculo = '{codigo}'";
                MySqlCommand sql = new MySqlCommand(query, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return resultado + " dado atualizado com sucesso!";
            }
            catch (Exception erro)
            {
                return $"Erro: {erro}";
            }
        }

        public string Deletar(int codigo)
        {
            try
            {
                string query = $"delete from veiculo where codigoveiculo = '{codigo}'";
                MySqlCommand sql = new MySqlCommand(query, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return resultado + " dado excluído!";
            }
            catch (Exception erro)
            {
                return $"Erro: {erro}";
            }
        }
    }
}
