using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GerenciadorDeTarefas.Models
{
    public class CardEtiqueta
    {
        [Key]
        public int Id { get; set; }

        public int CardId { get; set; }

        [ForeignKey("CardId")]
        public Card Card { get; set; }

        public int EtiquetaId { get; set; }

        [ForeignKey("EtiquetaId")]
        public Etiqueta Etiqueta { get; set; }
    }
}
