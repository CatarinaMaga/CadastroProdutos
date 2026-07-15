# Cadastro de Produtos

CRUD web em ASP.NET Core MVC (.NET 10), Entity Framework Core e SQLite. Um produto possui uma ou mais embalagens (1:N).

## Funcionalidades

- Cadastro, consulta, edição e exclusão de produtos.
- Uma ou mais embalagens por produto.
- Preço, unidade, fator de conversão e código de barras por embalagem.
- Validações no servidor e no navegador.
- Código único por produto e exclusão em cascata das embalagens.
- Padrão Facade para isolar o controller do acesso ao EF Core.

## Executar

```powershell
dotnet restore --configfile NuGet.Config
dotnet run
```

Abra a URL mostrada no terminal. O banco `cadastro-produtos.db` é criado automaticamente.

O `ProdutoFacade` implementa o padrão **Facade**: o controller não conhece consultas, persistência ou sincronização das embalagens.

## Tecnologias

- .NET 10 / ASP.NET Core MVC
- Entity Framework Core 10
- SQLite
- Bootstrap
