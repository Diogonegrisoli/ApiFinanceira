using System;

namespace ApiFinanceiro.Models
{
    public class Receita
    {
        public Guid Id { get; set; } = new Guid();
        public required string Descricao { get; set; }
        public required decimal Valor { get; set; }
        public required DateOnly DataPrevisao { get; set; }
        public DateOnly? DataRecebimento { get; set; }
        public required string Categoria { get; set; }
        public string? Observacao { get; set; }
        public required SituacaoReceita Situacao { get; set; }
    }

    public enum SituacaoReceita
    {
        Pendente,
        Recebido
    }
}