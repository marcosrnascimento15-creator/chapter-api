# Chapter API

API REST do aplicativo **Chapter**, para gerenciamento de livros. Desenvolvida como atividade de Desenvolvimento de APIs.

**Tecnologias:** ASP.NET Core (.NET 10) · Entity Framework Core · SQL Server · JWT · Swagger

## Estrutura do repositório

```
Chapter/
├── Chapter.WebApi/   → código-fonte da API
├── prints/           → evidências dos testes (capturas de tela)
├── db.sql            → script de criação do banco de dados
└── README.md
```

## Arquitetura em camadas

| Camada | Responsabilidade |
|---|---|
| Controllers | Recebem a requisição HTTP e devolvem o status adequado |
| Services | Regras de negócio e lançamento de exceções |
| Interfaces | Contratos entre as camadas |
| Repositories | Acesso a dados com Entity Framework Core |
| Contexts | `ChapterContext` (mapeamento das tabelas) |
| Models / DTOs | Entidades e objetos de entrada |
| Middlewares | `ExceptionMiddleware` (captura e trata exceções) |

## Como executar

1. Execute o `db.sql` no SSMS ou Azure Data Studio (cria o banco `Chapter`, as tabelas e os dados de teste).
2. Ajuste a connection string em `Chapter.WebApi/appsettings.json`:
   ```json
   "Default": "Server=SEU_SERVIDOR;Database=Chapter;Trusted_Connection=True;TrustServerCertificate=True;"
   ```
3. Na pasta `Chapter.WebApi`, execute:
   ```
   dotnet restore
   dotnet run
   ```
4. Abra `http://localhost:5000/swagger` no navegador.

## Endpoints

| Método | Rota | Acesso | Sucesso | Erros |
|---|---|---|---|---|
| POST | /api/Login | Público | 200 + token | 400, 401 |
| POST | /api/Usuarios | Público | 201 | 400, 409 |
| GET | /api/Livros | Público | 200 | – |
| GET | /api/Livros/{id} | Público | 200 | 404 |
| POST | /api/Livros | Autenticado | 201 | 400, 401 |
| PUT | /api/Livros/{id} | Autenticado | 204 | 400, 401, 404 |
| DELETE | /api/Livros/{id} | Administrador | 204 | 401, 403, 404 |

Os erros tratados pelo middleware retornam `{ "status": 404, "mensagem": "..." }`.

## Segurança

- Autenticação por **JWT Bearer** (HS256, expira em 120 minutos, com claims de id, e-mail e perfil).
- Autorização por **perfil**: a exclusão exige `Administrador`; criar e alterar exigem usuário autenticado.
- Senhas armazenadas com **PBKDF2-SHA256 + salt aleatório** (100.000 iterações), nunca em texto puro.
- O cadastro público cria sempre o perfil `Comum`, o que impede a auto-promoção a administrador.
- O login devolve a mesma mensagem para e-mail inexistente e senha incorreta.

**Usuário de teste:** `email@sp.br` / `Admin@123` (perfil Administrador).

## Pasta `prints`

A pasta `prints` foi criada neste repositório para reunir as **evidências dos testes** feitos pelo Swagger, mostrando o código de status de cada resposta. As imagens comprovam o funcionamento dos requisitos da atividade.

## Pasta `prints`

A pasta `prints` foi criada neste repositório para reunir as **evidências dos testes** feitos pelo Swagger, mostrando o código de status de cada resposta.

| Imagem | O que comprova |
|---|---|
| `http-200.png` | Consulta de livros (GET) com retorno 200 |
| `post-livros-201.png` | Cadastro de livro (POST) com retorno 201 |
| `http-403.png` | Acesso negado a usuário sem perfil Administrador (403) |
| `http-404.png` | Tratamento de erro para livro inexistente (404) |

### Visualização

![GET 200](prints/http-200.png)

![POST 201](prints/post-livros-201.png)

![403 - sem permissão](prints/http-403.png)

![404 - livro não encontrado](prints/http-404.png)

### Visualização

![Swagger](prints/01-swagger.png)
![Login](prints/02-login-200.png)
![GET](prints/03-get-livros-200.png)
![POST](prints/04-post-livros-201.png)
![PUT](prints/05-put-livros-204.png)
![DELETE](prints/06-delete-livros-204.png)
![404](prints/07-get-livros-404.png)
![401](prints/08-sem-token-401.png)
![403](prints/09-usuario-comum-403.png)
