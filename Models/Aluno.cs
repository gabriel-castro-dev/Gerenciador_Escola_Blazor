using System.ComponentModel.DataAnnotations;


namespace EscolaApp2.Models
{
    public class Aluno
    {
        public int Id { get; set; }


        [Required(ErrorMessage = "Nome é obrigatório")]
        [StringLength(120, ErrorMessage = "Máximo de {1} caracteres")]
        public string Nome { get; set; } = string.Empty;


        [Required(ErrorMessage = "Matrícula é obrigatória")]
        [StringLength(20, ErrorMessage = "Máximo de {1} caracteres")]
        public string Matricula { get; set; } = string.Empty;


        [Required(ErrorMessage = "Data de nascimento é obrigatória")]
        [DataType(DataType.Date)]
        public DateTime? DataNascimento { get; set; }


        public List<Turma> turmas { get; set; } = new();
    }
}
