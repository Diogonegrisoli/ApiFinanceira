using ApiFinanceiro.DataContexts;
using ApiFinanceiro.Dtos;
using ApiFinanceiro.Exceptions;
using ApiFinanceiro.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiFinanceiro.Services
{
    public class DespesaService
    {
        private readonly AppDbContext _context;

        public DespesaService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ICollection<Despesa>> FindAll()
        {
            try
            {
                return await _context.Despesas.ToListAsync();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<Despesa> Create(DespesaDto novaDespesa)
        {
            try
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

                return despesa;

            }
            catch (Exception ex)
            {
                throw;
            }
        }


        public async Task<Despesa> FindId(int id)
        {
            try
            {
                var despesa = await _context.Despesas.FirstOrDefaultAsync(x => x.Id == id);

                if (despesa is null)
                {
                    throw new ErrorServiceException($"", x => x.NotFound(new {message = $"Despesa {id} não encontrada." }));
                }

                return despesa;

            }
            catch (Exception ex)
            {
                throw;
            }
        }


        public async Task<Despesa> Update(int id, DespesaUpdateDto despesaDto)
        {
            try
            {
                var despesa = await FindId(id);

                var dataVencimento = new DateTime(despesaDto.DataVencimento.Year, despesaDto.DataVencimento.Month, despesaDto.DataVencimento.Day);
                var dataPagamento = new DateTime(despesaDto.DataPagamento.Year, despesaDto.DataPagamento.Month, despesaDto.DataPagamento.Day);

                despesa.Descricao = despesaDto.Descricao;
                despesa.Situacao = despesaDto.Situacao;
                despesa.DataVencimento = despesaDto.DataVencimento;
                despesa.DataPagamento = dataPagamento;
                despesa.Categoria = despesaDto.Categoria;

                if(dataPagamento < dataVencimento)
                {
                    throw new ErrorServiceException("", x => x.Conflict(new {message = "Somente é possível realizar o pagamento no dia de vencimento"}));
                }

                await _context.SaveChangesAsync();

                return despesa;

            }
            catch (Exception ex)
            {
                throw;
            }
        }


        public async Task Delete(int id)
        {
            try
            {
                var despesa = await FindId(id);

                _context.Despesas.Remove(despesa);
                await _context.SaveChangesAsync();

            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
