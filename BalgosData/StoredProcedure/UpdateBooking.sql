CREATE PROCEDURE [dbo].[UpdateBooking]
    @Id INT,
    @FirstName NCHAR(10),
    @LastName  NCHAR(10),
    @Email     NCHAR(50),
    @Phone     NVARCHAR(20)
AS
BEGIN

    UPDATE [dbo].[FlightBooking]
    SET
        FirstName = @FirstName,
        LastName  = @LastName,
        Email     = @Email,
        Phone     = @Phone
    WHERE Id = @Id;
END;
