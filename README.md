# ExoApi — Desenvolvimento de APIs
**Aluno:** Ytalo Daniel  
**Curso:** Programador Full-Stack — SENAI

Projeto baseado no material fornecido para a atividade de Context e método GET.

## Configuração

1. Instale o SDK .NET 6 (ou SDK 7 com runtime ASP.NET Core 6 instalado), VS Code, SQL Server e SSMS. O projeto utiliza net6.0, conforme o material didático. As versões 6 e 7 estão fora de suporte; utilize este projeto em ambiente local de estudo.
2. No SSMS, conecte-se ao servidor SQL e execute `cria-db.sql` uma vez em uma instância sem o banco ExoApi. O script cria o banco, as tabelas Projetos e Usuarios e os registros de exemplo.
3. Em `Exo.WebApi/appsettings.json`, ajuste a string de conexão se o nome da instância for diferente de `localhost\\SQLEXPRESS`. Para autenticação SQL, use a variável de ambiente `ConnectionStrings__ExoApi` e não coloque senhas reais no código.
4. Abra a pasta Exo.WebApi no VS Code, abra o terminal e execute:

```bash
dotnet restore
dotnet build
dotnet run
```

5. Acesse [http://localhost:5038/api/projetos](http://localhost:5038/api/projetos) para obter a listagem em JSON. Caso a porta seja diferente, use o endereço indicado no terminal. Para testar POST, PUT e DELETE no navegador, acesse [http://localhost:5038/swagger](http://localhost:5038/swagger).

## Endpoints

| Método | Rota | Resultado |
|---|---|---|
| GET | /api/projetos | 200 — lista dos projetos |
| GET | /api/projetos/{id} | 200 ou 404 |
| POST | /api/projetos | 201 — cadastro |
| PUT | /api/projetos/{id} | 204 — atualização ou 404 |
| DELETE | /api/projetos/{id} | 204 — exclusão ou 404 |

O POST e o PUT aceitam JSON como:

```json
{
  "nomeDoProjeto": "Projeto de teste",
  "area": "Tecnologia",
  "status": true
}
```

Campos obrigatórios ausentes, textos vazios ou acima de 150 caracteres retornam 400. Erros internos retornam 500 sem expor detalhes de conexão.

## Resultado esperado para a consulta inicial

Com o banco recém-criado, a rota GET retorna os três registros do script:

```json
[
  {"id":1,"nomeDoProjeto":"Projeto A - Obras BR","area":"Construção Civil","status":true},
  {"id":2,"nomeDoProjeto":"Projeto B - SENAI Fest","area":"Eventos","status":false},
  {"id":3,"nomeDoProjeto":"Projeto C - Hackathon Fest","area":"Eventos","status":true}
]
```

## Escopo

A atividade implementa Context, Model, Repository e Controller dos projetos, incluindo CRUD e validação. A tabela Usuarios permanece no script original para as etapas posteriores de autenticação. Os usuários do script são apenas exemplos de aula; não use as senhas de teste em produção.

A API deve ser executada localmente com o SQL Server configurado. O link de entrega contém o código-fonte, não um servidor .NET em execução.
