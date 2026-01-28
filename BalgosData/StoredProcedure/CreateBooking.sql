CREATE PROCEDURE [dbo].[CreateBooking]
    @Id INT = NULL,
    @FirstName NCHAR(10) = NULL, 
    @LastName NCHAR(10) = NULL, 
    @Email NCHAR(50) = NULL, 
    @Phone NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO [dbo].[FlightBooking]
        (Id, FirstName, LastName, Email, Phone)
    VALUES
        (@Id, @FirstName, @LastName, @Email, @Phone);
END;
