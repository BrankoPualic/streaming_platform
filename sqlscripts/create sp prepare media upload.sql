create procedure dbo.sp_PrepareMediaUpload
	@Name nvarchar(255),
	@Id uniqueidentifier output
as
begin
	set nocount on;
	set @Id = NEWID();
	insert into dbo.Media (Id, [Name], [Body])
	values (@Id, @Name, 0x);
end