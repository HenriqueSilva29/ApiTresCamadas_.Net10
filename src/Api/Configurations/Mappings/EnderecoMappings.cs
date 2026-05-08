using Api.ViewModels;
using Business.Models;

namespace Api.Configurations.Mappings
{
    public static class EnderecoMappings
    {
        public static Endereco ToEntity(this EnderecoViewModel dto)
        {
            return new Endereco
            {
                Id = dto.Id,
                FornecedorId = dto.FornecedorId,
                Logradouro = dto.Logradouro,
                Numero = dto.Numero,
                Complemento = dto.Complemento,
                Cep = dto.Cep,
                Bairro = dto.Bairro,
                Cidade = dto.Cidade,
                Estado = dto.Estado
            };
        }

        public static EnderecoViewModel ToViewModel(this Endereco endereco)
        {
            return new EnderecoViewModel
            {
                Id = endereco.Id,
                FornecedorId = endereco.FornecedorId,
                Logradouro = endereco.Logradouro,
                Numero = endereco.Numero,
                Complemento = endereco.Complemento,
                Cep = endereco.Cep,
                Bairro = endereco.Bairro,
                Cidade = endereco.Cidade,
                Estado = endereco.Estado
            };
        }

        public static IEnumerable<EnderecoViewModel> ToListViewModel(this IEnumerable<Endereco> enderecos)
        {
            return enderecos.Select(e => e.ToViewModel());
        }
    }
}
