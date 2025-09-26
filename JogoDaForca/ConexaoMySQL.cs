using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JogoDaForca
{
    public class ConexaoMySQL
    {
        // Método estático que abre e retorna uma conexão com o banco
        public static MySqlConnection ObterConexao()
        {
            // Usa a string de conexão da classe Database
            MySqlConnection conexao = new MySqlConnection(Database.ConnectionString);
            conexao.Open(); // Abre a conexão
            return conexao;
        }
    } 

}
