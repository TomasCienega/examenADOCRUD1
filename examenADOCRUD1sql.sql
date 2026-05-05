-- DESKTOP-JJ9DM3F\\SQLEXPRESS
create database examenADOCRUD1
use examenADOCRUD1

create table Departamento
(
	idDepartamento int identity(1,1),
	nombreDepartamento varchar(50),
	constraint PK_Departamento primary key (idDepartamento)
)
insert into Departamento(nombreDepartamento) values('RH'),('VENTAS'),('COMPRAS'),('IT'),('REDES')
select * from Departamento;

create table Empleado
(
	idEmpleado int identity(1,1),
	nombreEmpleado varchar(100),
	idDepartamento int,
	constraint PK_Empleado primary key (idEmpleado),
	constraint FK_Empl_Dep foreign key (idDepartamento)
							references Departamento(idDepartamento)
)
insert into Empleado(nombreEmpleado,idDepartamento)values('Ariel',1),('Kosuke',1)
select * from Empleado;
--=================== CREAR PROCEDIMIENTOS ALMACENADOS PARA DEPARTAMENTOS =========================

create procedure sp_ListarDeps
as 
begin
	select idDepartamento,nombreDepartamento 
	from Departamento ;
end

--=================== CREAR PROCEDIMIENTOS ALMACENADOS PARA EMPLEADOS =============================

create procedure sp_ListarEmpls
as
begin
	select e.idEmpleado, e.nombreEmpleado, d.idDepartamento,d.nombreDepartamento 
	from Empleado e 
	inner join Departamento d 
	on e.idDepartamento= d.idDepartamento
end

create procedure sp_ListaEmplsPorDep
(
	@idDepartamento int
)
as
begin
	select e.idEmpleado,e.nombreEmpleado, d.idDepartamento, d.nombreDepartamento
	from Empleado e 
	inner join Departamento d
	on e.idDepartamento = d.idDepartamento
	where d.idDepartamento = @idDepartamento
end

create procedure sp_ObtenerEmpl
(
	@idEmpleado int
)
as
begin
	select e.idEmpleado,e.nombreEmpleado, d.idDepartamento, d.nombreDepartamento
	from Empleado e 
	inner join Departamento d
	on e.idDepartamento = d.idDepartamento
	where e.idEmpleado = @idEmpleado
end

create procedure sp_GuardarEmpleado
(
	@nombreEmpleado varchar(100),
	@idDepartamento int
)
as
begin 
	insert into Empleado(nombreEmpleado,idDepartamento)values(@nombreEmpleado,@idDepartamento)
end

create procedure sp_EditarEmpleado
(
	@idEmpleado int,
	@nombreEmpleado varchar(100),
	@idDepartamento int
)
as
begin
	update Empleado 
	set nombreEmpleado = @nombreEmpleado,
	idDepartamento = @idDepartamento
	where idEmpleado = @idEmpleado
end

create procedure sp_EliminarEmpl
(
	@idEmpleado int
)
as
begin
	delete from Empleado
	where idEmpleado = @idEmpleado
end
