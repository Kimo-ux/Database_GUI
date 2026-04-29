namespace VehicleRentalSystem;

public static class DBConnection
{
    public static string ConnectionString { get; } =
        "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=VehicleRentalSystem;Integrated Security=True;TrustServerCertificate=True";
}