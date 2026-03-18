using ApiFinanceiro.DataContexts;
using ApiFinanceiro.Dtos;
using ApiFinanceiro.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ApiFinanceiro.Controllers
{
    [Route("/despesas")]
    [ApiController]
    public class DespesaController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DespesaController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet()]
        public async Task<IActionResult> FindAll()
        {
            try
            {
                var listaDespesas = await _context.Despesas.ToListAsync();
                return Ok(listaDespesas);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }

        }

        [HttpPost()]
        public async Task<IActionResult> Create([FromBody] DespesaDto novaDespesa)
        {
            var despesa = new Despesa
            {
                Descricao = novaDespesa.Descricao,
                Valor = novaDespesa.Valor,
                Categoria = novaDespesa.Categoria,
                DataVencimento = novaDespesa.DataVencimento,
                Situacao = "Pendente"
            };

            await _context.Despesas.AddAsync(despesa);
            await _context.SaveChangesAsync();

            return Created("", despesa);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> FindId(int id)
        {
            try
            {
                var despesa = await _context.Despesas.FirstOrDefaultAsync(x => x.Id == id);

                if (despesa is null)
                {
                    return NotFound(new { mensagem = "Despesa não localizada." });
                }

                return Ok(despesa);

            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] DespesaUpdateDto despesaDto)
        {
            try
            {
                var despesa = await _context.Despesas.FirstOrDefaultAsync(x => x.Id == id);

                if (despesa is null)
                {
                    return NotFound(new { mensagem = "Despesa não encotrada." });
                }

                var dataPagamento = new DateTime(despesaDto.DataPagamento.Year, despesaDto.DataPagamento.Month, despesaDto.DataPagamento.Day);

                despesa.Descricao = despesaDto.Descricao;
                despesa.Situacao = despesaDto.Situacao;
                despesa.DataVencimento = despesaDto.DataVencimento;
                despesa.DataPagamento = dataPagamento;
                despesa.Categoria = despesaDto.Categoria;

                await _context.SaveChangesAsync();

                return Ok(despesa);

            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var despesa = await _context.Despesas.FirstOrDefaultAsync(x => x.Id == id);

                if (despesa is null)
                {
                    return NotFound(new { mensagem = "Despesa não encontrada." });
                }

                _context.Despesas.Remove(despesa);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        //[HttpPost()]
        //public ActionResult Create([FromBody]DespesaDto novaDespesa)
        //{
        //    var despesa = new Despesa
        //    {
        //        Descricao = novaDespesa.Descricao,
        //        Valor = novaDespesa.Valor,
        //        Categoria = novaDespesa.Categoria,
        //        DataVencimento = novaDespesa.DataVencimento,
        //        Situacao = "Pendente"
        //    };

        //    listaDespesas.Add(despesa);

        //    return Created("", despesa);
        //}

        //[HttpGet("{id}")]
        //public ActionResult FindById(Guid id)
        //{
        //    var despesa = listaDespesas.FirstOrDefault(d => d.Id == id);

        //    if (despesa is null)
        //    {
        //        return NotFound(new { mensagem = $"Despesa #{id} não encontrada" });
        //    }

        //    return Ok(despesa);
        //}

        //[HttpPut("{id}")]
        //public ActionResult Update(Guid id, [FromBody] DespesaUpdateDto despesaDto)
        //{
        //    var despesa = listaDespesas.FirstOrDefault(d => d.Id == id);

        //    if (despesa is null)
        //    {
        //        return NotFound(new { mensagem = $"Despesa #{id} não encontrada" });
        //    }

        //    var dataPagamento = new DateTime(despesaDto.DataPagamento.Year, despesaDto.DataPagamento.Month, despesaDto.DataPagamento.Day);

        //    despesa.Descricao = despesaDto.Descricao;
        //    despesa.Valor = despesaDto.Valor;
        //    despesa.DataVencimento = despesaDto.DataVencimento;
        //    despesa.Categoria = despesaDto.Categoria;
        //    despesa.Situacao = despesaDto.Situacao;
        //    despesa.DataPagamento = dataPagamento;

        //    return Ok(despesa);
        //}

        //[HttpDelete("{id}")]
        //public ActionResult Remove(Guid id)
        //{
        //    var despesa = listaDespesas.FirstOrDefault(d => d.Id == id);

        //    if (despesa is null)
        //    {
        //        return NotFound(new { mensagem = $"Despesa #{id} não encontrada" });
        //    }

        //    listaDespesas.Remove(despesa);

        //    return NoContent();
        //}


    }
}
