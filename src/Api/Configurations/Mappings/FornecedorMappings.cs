using Api.ViewModels;
using Business.Models;

namespace Api.Configurations.Mappings
{
    public static class FornecedorMappings
    {
        public static Fornecedor ToEntity(this FornecedorViewModel dto)
        {
            return new Fornecedor
            {
                Id = dto.Id,
                Nome = dto.Nome,
                Documento = dto.Documento,
                TipoFornecedor = (TipoFornecedor)dto.TipoFornecedor,
                Endereco = dto.Endereco?.ToEntity()
            };
        }

        public static FornecedorViewModel ToViewModel(this Fornecedor fornecedor)
        {
            return new FornecedorViewModel
            {
                Id = fornecedor.Id,
                Nome = fornecedor.Nome,
                Documento = fornecedor.Documento,
                TipoFornecedor = (int)fornecedor.TipoFornecedor,
                Ativo = fornecedor.Ativo,
                Endereco = fornecedor.Endereco?.ToViewModel(),
                Produtos = fornecedor.Produtos?.ToListViewModel()
            };
        }

        public static IEnumerable<FornecedorViewModel> ToListViewModel(this IEnumerable<Fornecedor> fornecedores)
        {
            return fornecedores.Select(f => f.ToViewModel());
        }
    }
}
