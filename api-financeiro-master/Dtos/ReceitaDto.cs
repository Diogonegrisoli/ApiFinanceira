using System.ComponentModel.DataAnnotations;
using ApiFinanceiro.Models;
namespace ApiFinanceiro.Dtos
{
    public class ReceitaDto
    {
        [Required(ErrorMessage = "O campo descrição é obrigatório")]
        [MinLength(5,ErrorMessage = "Deve ter no mínimo 5 caracteres")]
        [MaxLength(200, ErrorMessage = "Máximo de 150 caracteres")]
        public required string Descricao { get; set; }

        [Required(ErrorMessage = "O valor é obrigatório")]
        public required decimal Valor { get; set; }

        [Required(ErrorMessage = "Deve ser informado uma data de previsão")]
        public required DateOnly DataPrevisao { get; set; }


        [Required(ErrorMessage = "Informe a categoria.")]
        public required string Categoria { get; set; }

        [Required]
        public required SituacaoReceita Situacao { get; set; }

    }
}
