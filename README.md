# Gerenciador de Tarefas

Este é um projeto ASP.NET Core MVC para gerenciamento de tarefas, com autenticação individual, cadastro de tipos de tarefas e funcionalidades completas de CRUD.

## Funcionalidades

- Cadastro, edição, visualização e exclusão de **Tipos de Tarefas**
- Cadastro, edição, visualização e exclusão de **Tarefas**
- Associação de tarefas a tipos
- Validação de dados com Data Annotations
- Autenticação de usuários (login e registro)
- Exibição de datas formatadas
- Restrição de acesso a funcionalidades via `[Authorize]`
- Interface web responsiva

## Tecnologias Utilizadas

- ASP.NET Core MVC (.NET 8)
- Entity Framework Core
- MySQL (via Pomelo.EntityFrameworkCore.MySql)
- Autenticação Individual
- Bootstrap (layout padrão)

## Instalação

1. **Clone o repositório:**
   ```
   git clone https://github.com/seuusuario/app-tarefas.git
   cd app-tarefas
   ```

2. **Restaure os pacotes:**
   ```
   dotnet restore
   ```

3. **Configure a string de conexão no `appsettings.json`:**
   ```json
   "DefaultConnection": "Server=localhost;Database=app_tarefas;User Id=seu_usuario;Password=sua_senha;"
   ```

4. **Aplique as migrations e crie o banco de dados:**
   ```
   dotnet ef database update
   ```

5. **Execute o projeto:**
   ```
   dotnet run
   ```

6. **Acesse no navegador:**
   ```
   http://localhost:5013
   ```

## Estrutura do Projeto

- **Models:** `Tipo`, `Tarefa`, `ErrorViewModel`
- **Data:** `ApplicationDbContext`, Migrations
- **Controllers:** `TiposController`, `TarefasController`
- **Views:** CRUD para Tipos e Tarefas, layout padrão
- **Autenticação:** Áreas de registro e login

## Comandos Úteis

- Gerar migration:
  ```
  dotnet ef migrations add NomeDaMigration
  ```
- Atualizar banco:
  ```
  dotnet ef database update
  ```
- Gerar controller com CRUD:
  ```
  dotnet aspnet-codegenerator controller -name NomeController -m NomeModel -dc ApplicationDbContext --relativeFolderPath Controllers --useDefaultLayout --referenceScriptLibraries
  ```

## Observações

- O projeto utiliza Data Annotations para validação dos campos.
- Apenas usuários autenticados podem acessar as funcionalidades principais.
- Datas são exibidas no formato `dd/MM/yyyy HH:mm`.
- Para customizar o layout, edite o arquivo `_Layout.cshtml`.

---

Desenvolvido para fins didáticos e acadêmicos.