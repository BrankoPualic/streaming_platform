create table dbo.Media
(
	[Id] [uniqueidentifier] rowguidcol not null unique,
	[SerialNumber] integer unique identity(1,1),
	[Name] nvarchar(255) not null,
	[Body] varbinary(max) filestream null
);
go