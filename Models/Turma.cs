using System.ComponentModel.DataAnnotations;

namespace EscolaApp2.Models
{
    public class Turma
    {
        public int Id { get; set; }


        [Required(ErrorMessage = "Código é obrigatório")]
        [StringLength(20)]
        public string Codigo { get; set; } = string.Empty; // ex: WEB101


        [Required(ErrorMessage = "Disciplina é obrigatória")]
        [StringLength(120)]
        public string Disciplina { get; set; } = string.Empty;


        [Range(2000, 2100, ErrorMessage = "Ano letivo inválido")]
        public int AnoLetivo { get; set; } = DateTime.Now.Year;
    }
}
