Create Procedure[dbo].[DeleteBooking]
	@Id NVARCHAR(40) = NULL
AS
BEGIN

	DELETE FROM [dbo].[FlightBooking]
	WHERE [Id] = @Id;
END