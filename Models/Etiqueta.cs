using System.ComponentModel.DataAnnotations;

namespace GerenciadorDeTarefas.Models
{
    public class Etiqueta
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nome { get; set; }

        public string Cor { get; set; } // Cor em formato hexadecimal (#FF5733)

        public ICollection<CardEtiqueta> CardEtiquetas { get; set; } = new List<CardEtiqueta>();
    }
}
