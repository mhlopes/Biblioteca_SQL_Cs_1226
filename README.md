# Biblioteca Universitária

Projeto de sistema de biblioteca feito com base no exercício pedido em aula.

## O que contém

- **`bd.sql`**: schema SQL Server com as tabelas, as procedures e os testes das regras de negócio.
- **`biblioteca-121226/`**: aplicação console em C# (.NET 10) que se conecta ao banco por uma connection string fixa no `Program.cs`. A aplicação chama as procedures para manipular o banco e faz as validações dos dados.
- **`modelo_er_biblioteca.png`**: modelo entidade-relacionamento.
- **`modelo_relacional.png`**: modelo relacional.