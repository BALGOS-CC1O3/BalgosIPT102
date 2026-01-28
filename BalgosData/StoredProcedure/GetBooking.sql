CREATE PROCEDURE [dbo].[GetBookingById]
    @Id INT
AS
BEGIN

    SELECT 
        Id,
        FirstName,
        LastName,
        Email,
        Phone
    FROM [dbo].[FlightBooking]
    WHERE Id = @Id;
END;
