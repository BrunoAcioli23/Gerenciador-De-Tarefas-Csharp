using System.ComponentModel.DataAnnotations;

namespace GerenciadorDeTarefas.Models
{
    public class List
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O titulo não pode ser nulo!")]
        public string Titulo { get; set; }

        public int Posicao { get; set; }

        public List<Card> Cartoes { get; set; } = new List<Card>();
    }
}
