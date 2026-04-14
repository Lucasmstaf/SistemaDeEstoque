# 📦 Sistema de Gerenciamento de Estoque (.NET 10)

Este é um sistema modular de gerenciamento de estoque desenvolvido em **.NET 10**. O projeto segue uma arquitetura distribuída, separando as responsabilidades em uma API de backend, uma interface de linha de comando (CLI) e uma biblioteca de modelos compartilhados.

---

> **Desenvolvido com auxílio de Inteligência Artificial**
> Este projeto foi concebido e implementado com o suporte de ferramentas de IA.

---

## 🚀 Arquitetura do Projeto

O sistema é dividido em três camadas principais:

1.  **`SistemaEstoque.Api` (Backend):** 
    *   Web API construída com ASP.NET Core.
    *   Gerencia a persistência de dados utilizando **Entity Framework Core**.
    *   Banco de dados local **SQLite** (`estoque.db`).
    *   Documentação interativa via **Swagger/OpenAPI**.
    *   Criação automática do banco de dados ao iniciar (`EnsureCreated`).

2.  **`SistemaEstoque.Cli` (Interface):**
    *   Aplicação de console que atua como interface para o usuário.
    *   Consome a API via **HTTP** utilizando `HttpClient`.
    *   Interface interativa para listar e cadastrar produtos diretamente pelo terminal.

3.  **`SistemaEstoque.Shared` (Modelos):**
    *   Biblioteca de classes contendo as entidades de domínio (ex: `Produto`).
    *   Garante que tanto a API quanto o CLI utilizem a mesma estrutura de dados, evitando inconsistências.

## 🛠️ Tecnologias Utilizadas

*   **Linguagem:** C# 13
*   **Framework:** .NET 10.0
*   **Banco de Dados:** SQLite
*   **ORM:** Entity Framework Core
*   **Comunicação:** JSON via REST API
*   **Documentação:** Swagger UI

## 📋 Pré-requisitos

*   [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) instalado.

## 🏃 Como Executar o Sistema

Para o funcionamento correto, a API deve estar rodando antes de iniciar o CLI.

### 1. Iniciar a API (Servidor)

Abra um terminal na pasta raiz e execute:

```powershell
dotnet run --project SistemaEstoque.Api
```

*   A API estará disponível em: `http://localhost:5041`
*   Acesse a documentação Swagger em: `http://localhost:5041/swagger`

### 2. Iniciar o CLI (Interface)

Abra **outro terminal** (mantendo o da API aberto) e execute:

```powershell
dotnet run --project SistemaEstoque.Cli
```

Siga as instruções na tela para gerenciar seu estoque.

## 📂 Estrutura de Pastas

```text
ws-gemini/
├── SistemaEstoque.Api/      # Servidor e Banco de Dados
├── SistemaEstoque.Cli/      # Interface de Usuário (Terminal)
├── SistemaEstoque.Shared/   # Modelos Compartilhados
└── SistemaEstoque.slnx      # Arquivo de Solução (.NET 10)
```

## 📝 Funcionalidades Implementadas

*   [x] Listagem de produtos cadastrados via CLI.
*   [x] Cadastro de novos produtos (Nome, Preço, Quantidade).
*   [x] Persistência em banco de dados SQLite.
*   [x] Tratamento de erros de conexão entre CLI e API.
*   [x] Logs informativos no console da API.
*   [x] Documentação automática de endpoints (Swagger).
