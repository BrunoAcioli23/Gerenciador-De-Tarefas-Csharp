using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GerenciadorDeTarefas.Models
{
    public class Card
    {
        [Key]
        public int Id { get; set; }

        public string Titulo { get; set; }

        public string Descricao { get; set; }

        public DateTime DataInicio { get; set; }

        public DateTime DataFim { get; set; }

        public int Posicao { get; set; }

        public int ListaId { get; set; }

        [ForeignKey("ListaId")]
        public List List { get; set; }

        public ICollection<CardEtiqueta> CardEtiquetas { get; set; } = new List<CardEtiqueta>();
    }
}
