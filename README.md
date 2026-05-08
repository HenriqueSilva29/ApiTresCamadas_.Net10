# API em 3 Camadas - .NET 10

Projeto desenvolvido durante o curso da [desenvolvedor.io](https://desenvolvedor.io/), com o objetivo de estudar e praticar os conceitos de uma arquitetura em 3 camadas usando ASP.NET Core.

O projeto original do curso utiliza .NET 7. Nesta versao, a implementacao foi adaptada para .NET 10 e o AutoMapper foi substituido por mapeamentos manuais em C#, usando classes estaticas e extension methods.

## Objetivo

Este repositorio tem foco didatico. A ideia principal e entender a separacao de responsabilidades entre as camadas de uma aplicacao simples, usando um CRUD como base para aplicar os conceitos.

O dominio utilizado trabalha com fornecedores, produtos e enderecos.

## Arquitetura

A solucao esta organizada em tres projetos principais:

```text
src/
  Api/        Camada de apresentacao, controllers, ViewModels, configuracoes e mappings
  Business/   Camada de negocio, entidades, interfaces, services, validacoes e notificacoes
  Data/       Camada de dados, DbContext, repositories, mappings do Entity Framework e migrations
```

### Api

Responsavel por expor os endpoints HTTP da aplicacao.

Contem:

- Controllers
- ViewModels
- Configuracao de injecao de dependencia
- Configuracao do OpenAPI, Swagger e Scalar
- Mapeamentos entre entidades e ViewModels

### Business

Responsavel pelas regras de negocio da aplicacao.

Contem:

- Entidades de dominio
- Interfaces de servicos e repositorios
- Services
- Validacoes com FluentValidation
- Sistema simples de notificacoes

### Data

Responsavel pela persistencia dos dados.

Contem:

- `MeuDbContext`
- Repositories
- Mapeamentos do Entity Framework Core
- Migrations

## Diferenca em relacao ao curso

O curso foi feito em .NET 7, mas este projeto foi atualizado para .NET 10.

Outra diferenca importante e que o AutoMapper nao foi utilizado. Em vez disso, os mapeamentos foram feitos manualmente com classes estaticas:

```text
src/Api/Configurations/Mappings/
  EnderecoMappings.cs
  FornecedorMappings.cs
  ProdutoMappings.cs
```

Exemplo da ideia usada:

```csharp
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
```

Essa abordagem deixa o mapeamento explicito, simples de acompanhar e sem dependencia de uma biblioteca externa para esse ponto do projeto.

## Tecnologias utilizadas

- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- FluentValidation
- Swagger
- Scalar

## Funcionalidades

- CRUD de fornecedores
- CRUD de produtos
- Relacionamento entre fornecedor, produto e endereco
- Validacoes de negocio
- Notificacoes de erros de dominio
- Repositories com Entity Framework Core
- Mapeamento manual entre ViewModels e entidades

## Endpoints principais

```text
GET     /api/fornecedores
GET     /api/fornecedores/{id}
POST    /api/fornecedores
PUT     /api/fornecedores/{id}
DELETE  /api/fornecedores/{id}

GET     /api/produtos
GET     /api/produtos/{id}
POST    /api/produtos
PUT     /api/produtos/{id}
DELETE  /api/produtos/{id}
```

## Como executar

### Pre-requisitos

- .NET 10 SDK
- SQL Server
- Visual Studio, Rider ou VS Code

### Banco de dados

A connection string esta configurada em:

```text
src/Api/appsettings.json
```

Exemplo atual:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=127.0.0.1,14333;Database=ApiTresCamadasNet10;User Id=sa;Password=YourStrongPassword123!;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

Altere a connection string conforme o seu ambiente.

### Aplicar migrations

Na raiz do projeto, execute:

```bash
dotnet ef database update --project src/Data --startup-project src/Api
```

### Executar a API

```bash
dotnet run --project src/Api
```

Com o perfil de desenvolvimento, a API fica disponivel em:

```text
https://localhost:7083
http://localhost:5119
```

Documentacao da API:

```text
https://localhost:7083/swagger
https://localhost:7083/scalar/v1
```

## Estrutura da solucao

```text
ApiTresCamadas.slnx
src/
  Api/
    Configurations/
    Controllers/
    ViewModels/
    Program.cs
  Business/
    Interfaces/
    Models/
    Notificacoes/
    Services/
  Data/
    Context/
    Mappings/
    Migrations/
    Repository/
```

## Observacao

Este projeto nao tem como objetivo ser uma API completa para producao. Ele foi construido como exercicio de arquitetura, separacao de responsabilidades e organizacao de uma aplicacao em camadas.
