using Api.ViewModels;
using Business.Models;

namespace Api.Configurations.Mappings
{
    public static class ProdutoMappings
    {
        public static Produto ToEntity(this ProdutoViewModel dto)
        {
            return new Produto
            {
                Id = dto.Id,
                FornecedorId = dto.FornecedorId,
                Nome = dto.Nome,
                Descricao = dto.Descricao,
                Valor = dto.Valor,
                DataCadastro = dto.DataCadastro,
                Ativo = dto.Ativo
            };
        }
        public static ProdutoViewModel ToViewModel(this Produto produto)
        {
            return new ProdutoViewModel
            {
                Id = produto.Id,
                FornecedorId = produto.FornecedorId,
                Nome = produto.Nome,
                Descricao = produto.Descricao,
                Valor = produto.Valor,
                DataCadastro = produto.DataCadastro,
                Ativo = produto.Ativo,
                NomeFornecedor = produto.Fornecedor?.Nome
            };
        }

        public static IEnumerable<ProdutoViewModel> ToListViewModel(this IEnumerable<Produto> produtos)
        {
            return produtos.Select(p => p.ToViewModel());
        }
    }
}
