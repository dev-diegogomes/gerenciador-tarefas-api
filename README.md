# Gerenciador de Tarefas API

API REST para gerenciamento de tarefas, desenvolvida em **C# com .NET 10**, utilizando Entity Framework Core e SQLite para persistência de dados.

## Tecnologias utilizadas

- C#
- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- Swagger / OpenAPI
- Git e GitHub

## Funcionalidades

- Criar tarefas.
- Listar todas as tarefas.
- Buscar tarefa por ID.
- Atualizar título e descrição.
- Atualizar parcialmente o status da tarefa.
- Excluir tarefas.
- Validar dados de entrada.
- Persistir informações em banco de dados SQLite.

## Status das tarefas

As tarefas possuem três estados possíveis:

- **0 — Pendente**
- **1 — Em andamento**
- **2 — Concluída**

## Endpoints

### GET — Listar todas as tarefas

`GET /api/Tarefas`

Retorna todas as tarefas cadastradas.

### GET — Buscar tarefa por ID

`GET /api/Tarefas/{id}`

Retorna uma tarefa específica pelo seu identificador.

### POST — Criar tarefa

`POST /api/Tarefas`

Cria uma nova tarefa.

### PUT — Atualizar tarefa

`PUT /api/Tarefas/{id}`

Atualiza o título e a descrição de uma tarefa existente.

### PATCH — Atualizar status

`PATCH /api/Tarefas/{id}/status`

Permite atualizar parcialmente o status de uma tarefa.

### DELETE — Excluir tarefa

`DELETE /api/Tarefas/{id}`

Remove uma tarefa pelo seu identificador.

## Estrutura do projeto

O projeto está organizado em pastas, separando as responsabilidades da aplicação.

### Controllers

Responsável por receber e gerenciar as requisições HTTP.

- `TarefasController.cs`

### Data

Responsável pelo contexto de acesso ao banco de dados.

- `AppDbContext.cs`

### DTOs

Responsáveis por definir os dados recebidos e enviados pela API.

- `CriarTarefaDto.cs`
- `AtualizarTarefaDto.cs`
- `AtualizarStatusTarefaDto.cs`
- `TarefaRespostaDto.cs`

### Models

Contém as entidades e os estados das tarefas.

- `Tarefa.cs`
- `StatusTarefa.cs`

### Services

Contém a lógica de negócio e as operações da aplicação.

- `ITarefaService.cs`
- `TarefaService.cs`

### Migrations

Contém as migrações utilizadas pelo Entity Framework Core para criar e atualizar a estrutura do banco de dados.

### Arquivos principais

- `Program.cs` — configuração e inicialização da aplicação.
- `appsettings.json` — configurações da aplicação.
- `GerenciadorTarefas.csproj` — configuração do projeto .NET.

## Como executar o projeto

### Pré-requisitos

- .NET SDK 10.0.
- Visual Studio com suporte ao .NET 10 ou Visual Studio Code.
- Ferramenta Entity Framework Core CLI (`dotnet-ef`).

### 1. Clonar o repositório

```bash
git clone https://github.com/dev-diegogomes/gerenciador-tarefas-api.git
```

### 2. Entrar na pasta do projeto

```bash
cd gerenciador-tarefas-api
```

### 3. Restaurar as dependências

```bash
dotnet restore
```

### 4. Atualizar o banco de dados

```bash
dotnet ef database update
```

### 5. Executar a aplicação

```bash
dotnet run
```

## Documentação da API

A documentação interativa dos endpoints está disponível pelo Swagger durante a execução da aplicação.

**Endereço local:**

`https://localhost:7029/swagger`

A porta pode variar conforme a configuração local.

## Banco de dados

O projeto utiliza **SQLite** com **Entity Framework Core** para persistência dos dados.

As migrations permitem controlar a criação e a evolução da estrutura do banco de dados.

## Decisões técnicas

- **API REST:** escolhida para disponibilizar as funcionalidades de gerenciamento de tarefas por meio de endpoints HTTP.
- **SQLite:** utilizado por ser um banco de dados local, leve e de fácil configuração, sem necessidade de um servidor externo.
- **Entity Framework Core:** utilizado para realizar o mapeamento objeto-relacional (ORM) e facilitar as operações de persistência dos dados.
- **DTOs:** utilizados para controlar os dados recebidos e retornados pela API, separando os contratos de comunicação das entidades do banco.
- **Services:** utilizados para separar as regras de negócio dos Controllers, melhorando a organização e a manutenção do código.
- **Migrations:** utilizadas para versionar e atualizar a estrutura do banco de dados.

## Melhorias futuras

- Implementar autenticação e autorização de usuários.
- Adicionar filtros e paginação na listagem de tarefas.
- Desenvolver testes unitários e de integração.
- Implementar registro de logs para acompanhamento de erros e operações.
- Adicionar funcionalidades de pesquisa e ordenação de tarefas.

## Testes da API

Os endpoints foram testados utilizando o Swagger, verificando o funcionamento das operações CRUD e das validações implementadas.

### Resultados dos testes

- **POST:** 201 Created — Criar tarefa.
- **GET:** 200 OK — Listar tarefas.
- **GET por ID:** 200 OK — Buscar tarefa.
- **PUT:** 204 No Content — Atualizar tarefa.
- **PATCH:** 204 No Content — Atualizar status.
- **DELETE:** 204 No Content — Excluir tarefa.

### Testes de validação

- Título com menos de 3 caracteres: **400 Bad Request**.
- Status inexistente: **400 Bad Request**.
- Busca de tarefa inexistente: **404 Not Found**.
- Cadastro com dados válidos: **201 Created**.

Todos os testes descritos foram executados e validados durante o desenvolvimento da aplicação.