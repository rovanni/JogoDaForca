using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JogoDaForca
{
    public class Palavra
    {
        // Propriedades da classe
        public int Id { get; set; }
        public string Texto { get; set; } = string.Empty;


        // Construtor padrão
        public Palavra()
        {
            Texto = string.Empty;// Inicializa com string vazia
        }

        // Construtor com parâmetros
        public Palavra(int id, string texto)
        {
            Id = id;
            Texto = texto.ToUpper(); // Garantir que a palavra esteja em maiúsculas
        }
    }

}
