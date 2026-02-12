📦 Catálogo de Produtos – Backend API (.NET 10 + SQLite)

API REST desenvolvida em ASP.NET Core (.NET 10) utilizando Entity Framework Core com SQLite para gerenciamento completo de produtos.

O projeto implementa CRUD completo, validações e integração com frontend React.

🚀 Tecnologias Utilizadas

.NET 10

ASP.NET Core Web API

Entity Framework Core

SQLite

LINQ

Arquitetura REST

CORS configurado para frontend

🌐 Porta da Aplicação

A API está configurada para rodar na porta:

http://localhost:5162


Executando com:

dotnet run

🧱 Arquitetura

O projeto segue uma estrutura organizada por responsabilidades:

Controllers  → Endpoints REST
Models       → Entidades do domínio
Data         → DbContext e configuração do banco
Database     → Arquivo SQLite gerado automaticamente


Essa organização melhora manutenção, leitura e escalabilidade.

🗄 Banco de Dados

O projeto utiliza SQLite, um banco leve baseado em arquivo.

O arquivo do banco é gerado automaticamente ao rodar a aplicação:

produtos.db


Configuração típica no Program.cs:

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=produtos.db"));

⚙️ Como Executar o Projeto
1️⃣ Clonar o repositório
git clone https://github.com/brenocmlo/CatalogoProdutos.Api.git
cd catalogo-produtos-back

2️⃣ Restaurar dependências
dotnet restore

3️⃣ Criar banco (caso use migrations)
dotnet ef database update

4️⃣ Executar aplicação
dotnet run


A API estará disponível em:

http://localhost:5162

📚 Endpoints Disponíveis
🔹 Listar Produtos
GET /api/produtos

🔹 Buscar Produto por ID
GET /api/produtos/{id}

🔹 Criar Produto
POST /api/produtos

🔹 Atualizar Produto
PUT /api/produtos/{id}

🔹 Deletar Produto
DELETE /api/produtos/{id}

✅ Funcionalidades Implementadas

CRUD completo de produtos

Persistência em SQLite

Validações:

Nome obrigatório (máx. 100 caracteres)

Preço obrigatório e maior que 0

Estoque não pode ser negativo

Categoria obrigatória

Integração com frontend React

CORS configurado

Atualização automática após operações

🔐 Configuração de CORS

No Program.cs:

builder.Services.AddCors(options =>
{options.AddPolicy("AllowFrontend",policy => { policy.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod(); });});

app.UseCors("AllowFrontend");


Permite integração com frontend rodando em porta diferente.

🧠 Decisões Técnicas
.NET 10

Escolhido por ser moderno, performático e amplamente utilizado no mercado.

SQLite

Escolhido por:

Simplicidade

Fácil configuração

Ideal para projetos de teste e desenvolvimento

Não exige servidor separado

Entity Framework Core

Facilita persistência de dados via LINQ e reduz código SQL manual.

🚧 Desafios Enfrentados

Configuração correta de CORS

Integração com frontend React

Implementação consistente das validações

Atualização automática da lista após CRUD

🔮 Melhorias Futuras

Com mais tempo seriam implementados:

DTOs para melhor controle de dados

AutoMapper

Paginação e ordenação

Tratamento global de exceções

Testes automatizados (xUnit)

Autenticação JWT

Dockerização

Deploy em Azure
