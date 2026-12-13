create database biblioteca_matheuslopes;
go

use biblioteca_matheuslopes;
go


create table autor(
	id_autor int identity(1,1) not null,
	nome varchar(80) not null,
	nacionalidade varchar(30) null,

	constraint pk_autor primary key (id_autor)
);
go

create table livro(
	isbn varchar(13) not null,
	titulo varchar(80) not null,
	editora varchar(80) null,
	ano_publicacao int null,
	qt_disponivel int not null default 0,

	constraint pk_livro primary key (isbn),
	constraint ck_livro_isbn check (len(isbn) = 13 and isbn not like '%[^0-9]%'),
	constraint ck_ano_publicacao check (ano_publicacao <= year(getdate())),
	constraint ck_qt_disponivel check (qt_disponivel >= 0)
);
go

create table autor_livro(
	isbn varchar(13) not null,
	id_autor int not null,

	constraint pk_autor_livro primary key (isbn, id_autor),
	constraint fk_autor_livro_livro foreign key (isbn) references livro (isbn),
	constraint fk_autor_livro_autor foreign key (id_autor) references autor (id_autor)
);
go

create table cliente(
	id_cliente int identity(1,1) not null,
	nome varchar(80) not null,
	email varchar(100) not null,
	telefone varchar(11) null,
	data_cadastro date not null default cast(getdate() as date),

	constraint pk_cliente primary key (id_cliente),
	constraint uq_cliente_email unique (email),
	constraint ck_cliente_email check (email like '_%@5by5.com.br' and email not like '%@%@%' and email not like '% %'),
	constraint ck_cliente_telefone check (len(telefone) = 11 and telefone not like '%[^0-9]%')
);
go

create table emprestimo(
	id_emprestimo int identity(1,1) not null,
	isbn varchar(13) not null,
	id_cliente int not null,
	data_emprestimo date not null default cast(getdate() as date),
	data_prevista as dateadd(day, 7, data_emprestimo) persisted,
	data_devolucao date null,
	status_emprestimo varchar(10) not null default 'ativo',

	constraint pk_emprestimo primary key (id_emprestimo),
	constraint fk_emprestimo_livro foreign key (isbn) references livro (isbn),
	constraint fk_emprestimo_cliente foreign key (id_cliente) references cliente (id_cliente),
	constraint ck_status_emprestimo check (status_emprestimo in ('ativo', 'devolvido', 'atrasado'))
);
go

--------------------

create proc sp_inserir_autor
	@nome varchar(80),
	@nacionalidade varchar(30) = null
as begin
	set nocount on;
	insert into autor (nome, nacionalidade) values (@nome, @nacionalidade);
end
go

create proc sp_inserir_livro
	@isbn varchar(13),
	@titulo varchar(80),
	@editora varchar(80) = null,
	@ano_publicacao int = null,
	@qt_disponivel int = 0
as begin
	set nocount on;
	insert into livro (isbn, titulo, editora, ano_publicacao, qt_disponivel)
	values (@isbn, @titulo, @editora, @ano_publicacao, @qt_disponivel);
end
go

create proc sp_vincular_autor_livro
	@isbn varchar(13),
	@id_autor int
as begin
	set nocount on;
	insert into autor_livro (isbn, id_autor) values (@isbn, @id_autor);
end
go

create proc sp_inserir_cliente
	@nome varchar(80),
	@email varchar(100),
	@telefone varchar(11) = null
as begin
	set nocount on;
	insert into cliente (nome, email, telefone) values (@nome, @email, @telefone);
end
go

create proc sp_marcar_atrasados
as begin
	set nocount on;
	update emprestimo
	set status_emprestimo = 'atrasado'
	where status_emprestimo = 'ativo'
	  and data_prevista < cast(getdate() as date);
end
go

create proc sp_pegar_emprestimo
	@isbn varchar(13),
	@id_cliente int
as begin
	set nocount on;
	set xact_abort on;

	exec sp_marcar_atrasados;

	if exists (select 1 from emprestimo where id_cliente = @id_cliente and status_emprestimo = 'atrasado')
		throw 50001, 'Cliente possui emprestimo atrasado.', 1;

	begin tran;
		update livro set qt_disponivel = qt_disponivel - 1
		where isbn = @isbn and qt_disponivel > 0;

		if @@rowcount = 0
		begin
			rollback;
			throw 50002, 'Livro inexistente ou sem exemplar disponivel.', 1;
		end

		insert into emprestimo (isbn, id_cliente) values (@isbn, @id_cliente);
	commit;
end
go

create proc sp_devolver_emprestimo
	@id_emprestimo int
as begin
	set nocount on;

	begin tran;
		update emprestimo
		set status_emprestimo = 'devolvido',
		    data_devolucao = cast(getdate() as date)
		where id_emprestimo = @id_emprestimo
		  and status_emprestimo in ('ativo', 'atrasado');

		if @@rowcount = 0
		begin
			rollback;
			throw 50003, 'Emprestimo inexistente ou ja devolvido.', 1;
		end

		update livro set qt_disponivel = qt_disponivel + 1
		where isbn = (select isbn from emprestimo where id_emprestimo = @id_emprestimo);
	commit;
end
go

---------

exec sp_inserir_autor 'Machado de Assis', 'Brasileira';
exec sp_inserir_autor 'Andrew Tanenbaum', 'Americana';
exec sp_inserir_autor 'Herbert Bos', 'Holandesa';
exec sp_inserir_autor 'Autor Sem Nacionalidade';

exec sp_inserir_livro '9788535910667', 'Dom Casmurro', 'Companhia das Letras', 1899, 3;
exec sp_inserir_livro '9788543005683', 'Sistemas Operacionais Modernos', 'Pearson', 2015, 1;
exec sp_inserir_livro '9780000000001', 'Livro Sem Editora';

exec sp_vincular_autor_livro '9788535910667', 1;
exec sp_vincular_autor_livro '9788543005683', 2; -- coautoria
exec sp_vincular_autor_livro '9788543005683', 3;
exec sp_vincular_autor_livro '9780000000001', 4;

exec sp_inserir_cliente 'Ana Souza', 'ana@5by5.com.br', '11999990000';
exec sp_inserir_cliente 'Bruno Lima', 'bruno@5by5.com.br';
exec sp_inserir_cliente 'Carla Dias', 'carla@5by5.com.br';

exec sp_pegar_emprestimo '9788535910667', 1; -- Ana pega Dom Casmurro
exec sp_pegar_emprestimo '9788543005683', 2; -- Bruno pega o último SO
exec sp_devolver_emprestimo 2;              -- Bruno devolve

-------

-- simula um empréstimo antigo (atrasado) da Carla
insert into emprestimo (isbn, id_cliente, data_emprestimo) values ('9788535910667', 3, dateadd(day, -10, getdate()));
update livro set qt_disponivel = qt_disponivel - 1 where isbn = '9788535910667';
go

-- testes de regra (cada um deve dar erro; o go separa pra um erro não interromper os outros):
exec sp_pegar_emprestimo '9788543005683', 3; -- Carla atrasada
go
exec sp_pegar_emprestimo '9780000000001', 1; -- sem exemplar
go
exec sp_devolver_emprestimo 2;               -- já devolvido
go
exec sp_inserir_cliente 'X', 'x@gmail.com';  -- e-mail fora do domínio
go


exec sp_marcar_atrasados;

-- livros com seus autores
select l.isbn, l.titulo, l.editora, l.ano_publicacao, l.qt_disponivel, a.nome as autor
from livro l
join autor_livro al on al.isbn = l.isbn
join autor a on a.id_autor = al.id_autor
order by l.titulo;

-- empréstimos com cliente e livro
select e.id_emprestimo, c.nome as cliente, l.titulo, e.data_emprestimo,
       e.data_prevista, e.data_devolucao, e.status_emprestimo
from emprestimo e
join cliente c on c.id_cliente = e.id_cliente
join livro l on l.isbn = e.isbn
order by e.id_emprestimo;

-- clientes bloqueados (com atraso)
select distinct c.id_cliente, c.nome
from cliente c
join emprestimo e on e.id_cliente = c.id_cliente
where e.status_emprestimo = 'atrasado';
go


-- ve tudo

-- select * from autor;
-- select * from livro;
-- select * from autor_livro;
-- select * from cliente;
-- select * from emprestimo;

-- reseta infos

-- delete from emprestimo;
-- delete from autor_livro;
-- delete from livro;
-- delete from cliente;
-- delete from autor;
-- go

-- dbcc checkident ('emprestimo', reseed, 0);
-- dbcc checkident ('cliente', reseed, 0);
-- dbcc checkident ('autor', reseed, 0);
-- go

