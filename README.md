# Dog API - API para gerenciamento de cachorros

Esta é uma API REST em C# para gerenciar informações de cachorros, incluindo nome, apelido e status, com persistência em banco de dados MySQL.

## Funcionalidades

- ✅ Criar cachorro (POST)
- ✅ Buscar cachorro por ID (GET)
- ✅ Listar todos os cachorros (GET)
- ✅ Editar nome e/ou apelido (PUT)
- ✅ Editar status (PATCH)
- ✅ Deletar cachorro (DELETE)
- ✅ Persistência em banco MySQL
- ✅ Entity Framework Core
- ✅ Docker e Docker Compose

## Tecnologias

- **.NET 8** - Framework principal
- **Entity Framework Core** - ORM
- **MySQL 8.0** - Banco de dados
- **Docker** - Containerização
- **Swagger** - Documentação da API

## Como executar com Docker

1. Clone o repositório
2. Execute o comando:
```bash
docker-compose up --build
```

3. A API estará disponível em: `http://localhost:8080`
4. O MySQL estará disponível em: `localhost:3306`

## Banco de Dados

### Configuração MySQL
- **Host**: localhost:3306
- **Database**: dogapi
- **User**: root
- **Password**: rootpassword

### Estrutura da Tabela `dogs`
```sql
CREATE TABLE dogs (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    apelido VARCHAR(100) NOT NULL,
    status_atual BOOLEAN DEFAULT TRUE,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
);
```

## Endpoints

### POST /api/dogs
Cria um novo cachorro
```json
{
  "nome": "Rex",
  "apelido": "Rexinho"
}
```

### GET /api/dogs
Lista todos os cachorros

### GET /api/dogs/{id}
Busca um cachorro por ID

### PUT /api/dogs/{id}
Atualiza nome e/ou apelido
```json
{
  "nome": "Rex Atualizado",
  "apelido": "Rexinho Novo"
}
```

### PATCH /api/dogs/{id}/status
Atualiza o status do cachorro
```json
{
  "statusAtual": false
}
```

### DELETE /api/dogs/{id}
Deleta um cachorro

## Swagger

Acesse `http://localhost:8080/swagger` para ver a documentação interativa da API.

## Desenvolvimento Local

Para executar localmente sem Docker:

1. Instale o .NET 8 SDK
2. Configure uma instância MySQL local
3. Atualize a connection string em `appsettings.json`
4. Execute:
```bash
dotnet restore
dotnet run
```
# searSharkNotInJS
