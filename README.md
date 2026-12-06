# gerenciador-tarefas-api
Gerenciador de tarefas em .NET 10: API REST com Entity Framework Core, Migrations e SQLite.
Tecnologias utilizadas

TECNOLOGIAS UTILIZADAS:

C#
.NET 10
ASP.NET Core Web API
Entity Framework Core
SQLite
Swagger / OpenAPI
Git e GitHub

FUNCIONALIDADES:

Criar tarefas.
Listar todas as tarefas.
Buscar tarefa por ID.
Atualizar título e descrição.
Atualizar parcialmente o status da tarefa.
Excluir tarefas.
Validar dados de entrada.
Persistir informações em banco de dados SQLite.
Status das tarefas

STATUS DAS TAREFAS:

As tarefas possuem três estados:
Valor             Status
0                 Pendente
1                 Em andamento
2                 Concluída

ENDPOINTS:

Método HTTP      Endpoint                       Descrição
GET              /api/Tarefas                   Listar todas as tarefas
GET              /api/Tarefas/{id}              Buscar tarefa por ID
POST             /api/Tarefas                   Criar tarefa
PUT              /api/Tarefas/{id}              Atualizar tarefa
PATCH            /api/Tarefas/{id}/status       Atualizar status
DELETE           /api/Tarefas/{id}              Excluir tarefa

ESTRUTURA DO PROJETO:

GerenciadorTarefas/
├── Controllers/
│   └── TarefasController.cs
├── Data/
│   └── AppDbContext.cs
├── DTOs/
│   ├── CriarTarefaDto.cs
│   ├── AtualizarTarefaDto.cs
│   ├── AtualizarStatusTarefaDto.cs
│   └── TarefaRespostaDto.cs
├── Models/
│   ├── Tarefa.cs
│   └── StatusTarefa.cs
├── Services/
│   ├── Interfaces/
│   │   └── ITarefaService.cs
│   └── TarefaService.cs
├── Migrations/
├── Program.cs
└── appsettings.json

COMO EXECUTAR O PROJETO:

Pré-requisitos:
.NET SDK 10.0
Visual Studio com suporte ao .NET 10 ou Visual Studio Code.

Executando:

1-	Clone o repositório:
	git clone https://github.com/dev-diegogomes/gerenciador-tarefas-api.git

2-	Entre na pasta do projeto:
	cd gerenciador-tarefas-api

3-	Restaure as dependências:
	dotnet restore

4-	Execute as migrations para criar o banco de dados:
	dotnet ef database update

5-	Execute a aplicação:
	dotnet run

DOCUMENTAÇÃO DA API:

A documentação interativa está disponível pelo Swagger durante a execução da aplicação:
https://localhost:7029/swagger
A porta pode variar conforme a configuração local.

BANCO DE DADOS:
O projeto utiliza SQLite com Entity Framework Core para persistência dos dados.
As migrations são utilizadas para controlar a criação e evolução da estrutura do banco.

TESTES API:

Os endpoints foram testados utilizando o Swagger, verificando o funcionamento das operações CRUD e das validações implementadas.

RESULTADO DOS TESTES:

Operação                     Resultado 
Criar tarefa (POST)          201 Created 
Listar tarefas (GET)         200 OK 
Buscar tarefa por ID (GET)   200 OK 
Atualizar tarefa (PUT)       204 No Content 
Atualizar status (PATCH)     204 No Content 
Excluir tarefa (DELETE)      204 No Content 

TESTE DE VALIDAÇÃO:

Também foram realizados testes para verificar o comportamento da API diante de dados inválidos.

 Cenário                                   Resultado 
 Título com menos de 3 caracteres          400 Bad Request 
 Status inexistente                        400 Bad Request 
 Busca de tarefa inexistente               404 Not Found 
 Cadastro com dados válidos                201 Created 

Todos os testes descritos foram executados e validados durante o desenvolvimento da aplicação.
