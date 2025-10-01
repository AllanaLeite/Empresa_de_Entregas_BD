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
    class DAOEncomenda
    {
        public MySqlConnection conexao;
        public string dados;
        public string comando;
        public int[] codigoEncomenda;
        public string[] descricao;
        public DateTime[] dataSaida;
        public DateTime[] dataChegada;
        public int[] codigoCliente;
        public int[] codigoEntregador;

        public int i;
        public int contador;
        public string msg;

        public DAOEncomenda()
        {
            conexao = new MySqlConnection("server=localhost;DataBase=empresadeencomendas;Uid=root;Password=;Convert Zero DateTime=True");
            try
            {
                conexao.Open();
                Console.WriteLine("Conectado com sucesso à Encomenda!");
            }
            catch (Exception erro)
            {
                Console.WriteLine($"Erro: {erro}");
                conexao.Close();
            }
        }

        public void Inserir(string descricao, DateTime dataSaida, DateTime dataChegada, int codigoCliente, int codigoEntregador)
        {
            try
            {
                dados = $"('', '{descricao}', '{dataSaida:yyyy-MM-dd}', '{dataChegada:yyyy-MM-dd}', '{codigoCliente}', '{codigoEntregador}')";
                comando = $"insert into encomenda(codigoencomenda, descricao, datasaida, datachegada, codigocliente, codigoentregador) values {dados}";
                MySqlCommand sql = new MySqlCommand(comando, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                Console.WriteLine($"Encomenda inserida com sucesso! {resultado}");
            }
            catch (Exception erro)
            {
                Console.WriteLine($"Erro ao inserir encomenda: {erro}");
            }
        }

        public void PreencherVetor()
        {
            string query = "select * from encomenda";
            codigoEncomenda = new int[100];
            descricao = new string[100];
            dataSaida = new DateTime[100];
            dataChegada = new DateTime[100];
            codigoCliente = new int[100];
            codigoEntregador = new int[100];

            for (i = 0; i < 100; i++)
            {
                codigoEncomenda[i] = 0;
                descricao[i] = "";
                dataSaida[i] = DateTime.MinValue;
                dataChegada[i] = DateTime.MinValue;
                codigoCliente[i] = 0;
                codigoEntregador[i] = 0;
            }

            MySqlCommand coletar = new MySqlCommand(query, conexao);
            MySqlDataReader leitura = coletar.ExecuteReader();

            i = 0;
            contador = 0;
            while (leitura.Read())
            {
                codigoEncomenda[i] = Convert.ToInt32(leitura["codigoencomenda"]);
                descricao[i] = leitura["descricao"] + "";
                dataSaida[i] = Convert.ToDateTime(leitura["datasaida"]);
                dataChegada[i] = Convert.ToDateTime(leitura["datachegada"]);
                codigoCliente[i] = Convert.ToInt32(leitura["codigocliente"]);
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
                msg += $"\nCódigo: {codigoEncomenda[i]}" +
                       $"\nDescrição: {descricao[i]}" +
                       $"\nData Saída: {dataSaida[i]:dd/MM/yyyy}" +
                       $"\nData Chegada: {dataChegada[i]:dd/MM/yyyy}" +
                       $"\nCódigo Cliente: {codigoCliente[i]}" +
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
                if (codigoEncomenda[i] == codigo)
                {
                    msg = $"\nCódigo: {codigoEncomenda[i]}" +
                          $"\nDescrição: {descricao[i]}" +
                          $"\nData Saída: {dataSaida[i]:dd/MM/yyyy}" +
                          $"\nData Chegada: {dataChegada[i]:dd/MM/yyyy}" +
                          $"\nCódigo Cliente: {codigoCliente[i]}" +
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
                string query = $"update encomenda set {campo} = '{novoDado}' where codigoencomenda = '{codigo}'";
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
                string query = $"delete from encomenda where codigoencomenda = '{codigo}'";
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
