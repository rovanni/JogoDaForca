using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JogoDaForca
{
    // Classe estática para gerenciar a conexão com o banco de dados MySQL
    public static class Database
    {
        // String de conexão com o banco de dados
        public static string ConnectionString =
            "Server=localhost;" +
            "Database=jogodafortuna;" +
            "Uid=root;" +
            "Pwd=;";
        // Método para obter uma nova conexão MySQL
        public static MySqlConnection GetConnection() => new MySqlConnection(ConnectionString);
    }
}
