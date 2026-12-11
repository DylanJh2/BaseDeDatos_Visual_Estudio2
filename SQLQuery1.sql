Create Database Universidad;
GO
USE Universidad;
Go
Create Table Estudiante (
	id Int Primary Key Identity (1,1),
	Nombre Varchar (50) Not Null,
	Apellido Varchar(50) Not Null,
	Correo	Varchar(100) Not Null
);
Insert INTO Estudiante (Nombre, Apellido, Correo)
Values ('Juan ', 'Perez', 'Juanperez@gamil.com');
Insert INTO Estudiante (Nombre, Apellido, Correo)
Values ('Mathias', 'Chavez', 'Mathias@gamil.com');
Insert INTO Estudiante (Nombre, Apellido, Correo)
Values ('Pedro ', 'Carapaz', 'Pedro@gamil.com');
select * from Estudiante