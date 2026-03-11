using System.ComponentModel.DataAnnotations;
using ApiFinanceiro.Models;

namespace ApiFinanceiro.Dtos
{
    public class ReceitaUpdateDto : ReceitaDto
    {
        [Required]
        public DateOnly DataRecebimento { get; set; }

    }
}
