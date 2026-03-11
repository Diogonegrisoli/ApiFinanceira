using ApiFinanceiro.Dtos;
using ApiFinanceiro.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiFinanceiro.Controllers
{
    [Route("/receita")]
    [ApiController]

    public class ReceitaController : ControllerBase
    {
        private static List<Receita> listaReceitas = new()
        {
            new Receita
            {
                Id = Guid.NewGuid(),
                Descricao = "BBDC4",
                DataPrevisao = new DateOnly(2026,03,15),
                Valor = 1.50m,
                DataRecebimento = new DateOnly(2026,03,10),
                Categoria = "Renda Variável",
                Situacao = SituacaoReceita.Recebido

            },
            new Receita{
                Id= Guid.NewGuid(),
                Descricao = "Tesouro Direto",
                DataPrevisao = new DateOnly(2026,04, 01),
                Valor = 12,
                Categoria = "Renda Fixa",
                Situacao = SituacaoReceita.Pendente
            }
        };


        [HttpGet]
        public ActionResult FindAll()
        {
            return Ok(listaReceitas);
        }

        [HttpGet("{id}")]
        public ActionResult GetReceitaId (Guid id)
        {
            var receita = listaReceitas.FirstOrDefault(d => d.Id == id);

            if (receita is null)
            {
                return NotFound(new { Mensagem = $"Receita com o id {id} não encontrado."});
            }

            return Ok(receita);
        }

        [HttpPost]
        public ActionResult PostReceita([FromBody] ReceitaDto novaReceita)
        {
            var receitas = new Receita
            {
                Descricao = novaReceita.Descricao,
                Valor = novaReceita.Valor,
                DataPrevisao = novaReceita.DataPrevisao,
                Categoria = novaReceita.Categoria,
                Situacao = novaReceita.Situacao
            };

            listaReceitas.Add(receitas);

            return Created("", receitas);
        }


        [HttpPut("{id}")]
        public ActionResult PutReceita (Guid id, [FromBody] ReceitaUpdateDto receitaDto)
        {
            var receita = listaReceitas.FirstOrDefault (x => x.Id == id);

            if (receita is null)
            {
                return NotFound(new { Mensagem = $"Receita com o Id {id} não encontrado."});
            }

            var dataRecebimento = new DateOnly(receitaDto.DataRecebimento.Year, receitaDto.DataRecebimento.Month, receitaDto.DataRecebimento.Day);

            receita.DataRecebimento = dataRecebimento;
            receita.Situacao = receitaDto.Situacao;
            receita.Descricao = receitaDto.Descricao;
            receita.DataPrevisao = receitaDto.DataPrevisao;
            receita.Valor = receitaDto.Valor;
            receita.Categoria = receitaDto.Categoria;

            return Ok(receita);
        }


        [HttpDelete ("{id}")]
        public ActionResult DeleteReceita (Guid id)
        {
            var receita = listaReceitas.FirstOrDefault(x => x.Id == id);

            if (receita is null)
            {
                return NotFound(new { Mensagem = $"Receita com o id {id} não encontrado."});
            }
            else
            {
                listaReceitas.Remove(receita);

                return Ok(new { Mensagem = $"Receita com o ID {id} foi excluído com sucesso!" });
            }
            
        }
    }
}
