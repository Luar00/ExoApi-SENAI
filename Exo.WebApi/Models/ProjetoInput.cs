using System.ComponentModel.DataAnnotations;

namespace Exo.WebApi.Models
{
    public class ProjetoInput
    {
        [Required, StringLength(150)]
        public string NomeDoProjeto { get; set; }

        [Required, StringLength(150)]
        public string Area { get; set; }

        [Required]
        public bool? Status { get; set; }
    }
}
