using System.ComponentModel.DataAnnotations;

namespace Exo.WebApi.Models
{
    public class Projeto
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string NomeDoProjeto { get; set; }

        [Required, MaxLength(150)]
        public string Area { get; set; }

        public bool Status { get; set; }
    }
}
