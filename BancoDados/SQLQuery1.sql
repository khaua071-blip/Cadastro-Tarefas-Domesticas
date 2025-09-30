use Corporativo

go
create table Tarefa


(
	IdTarefa int not null,
	NomeTarefa VARCHAR (30),
	Descricao VARCHAR (400),
	DataTarefa datetime ,
	Prioridade int ,
	Responsavel VARCHAR (30)
)