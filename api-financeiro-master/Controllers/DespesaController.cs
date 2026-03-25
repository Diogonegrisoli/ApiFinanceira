using ApiFinanceiro.DataContexts;
using ApiFinanceiro.Dtos;
using ApiFinanceiro.Exceptions;
using ApiFinanceiro.Models;
using ApiFinanceiro.Services;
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

        private readonly DespesaService _service;
       

        public DespesaController(AppDbContext context, DespesaService service)
        {
            _context = context;
            _service = service;
        }

        [HttpGet()]
        public async Task<IActionResult> FindAll()
        {
            try
            {
                var listaDespesas = await _service.FindAll();
                return Ok(listaDespesas);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }

        }

       
        //    var dataPagamento = new DateTime(despesaDto.DataPagamento.Year, despesaDto.DataPagamento.Month, despesaDto.DataPagamento.Day);

        //    despesa.Descricao = despesaDto.Descricao;
        //    despesa.Valor = despesaDto.Valor;
        //    despesa.DataVencimento = despesa
        
        [HttpPost()]
        public async Task<IActionResult> Create([FromBody] DespesaDto novaDespesa)
        {
            var despesa = await _service.Create(novaDespesa);

            return Created("", despesa);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> FindId(int id)
        {
            try
            {
                var despesa = await _service.FindId(id);

                return Ok(despesa);

            }
            catch (ErrorServiceException ex)
            {
                return ex.ToActionResult(this);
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
                var despesa = await _service.Update(id, despesaDto);
                return Ok(despesa);

            }
            catch (ErrorServiceException ex)
            {
                return ex.ToActionResult(this);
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
                await _service.Delete(id);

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
//Dto.DataVencimento;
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
