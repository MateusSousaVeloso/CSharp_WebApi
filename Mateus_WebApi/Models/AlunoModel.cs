using System.ComponentModel.DataAnnotations;
using Mateus_WebApi.Enums;

namespace Mateus_WebApi.Models
{
    public class AlunoModel
    {
        [Key]
        public int Id { get; set; }
        public string Nome { get; set; }
        public int Idade { get; set; }
        public CursoEnum Curso { get; set; }
        public TurnoEnum Turno { get; set; }
        public bool Ativo { get; set; }
        public DateTime CriadoEm { get; set; } = DateTime.Now.ToLocalTime();
        public DateTime AtualizadoEm { get; set; } = DateTime.Now.ToLocalTime();
    }
}
