using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Ciclo09WS.Models
{
    [Table("Agencias")]
    public class Agencia
    {
        [Key]
        public int Codigo { get; set; }
        public string Nome { get; set; }
        public string Cidade { get; set; }
        public string estadoUF  { get; set; }
    }
}
