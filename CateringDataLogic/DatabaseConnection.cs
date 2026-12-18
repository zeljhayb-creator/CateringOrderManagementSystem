using System;
using MySqlConnector;

namespace CateringDataLogic
{
    public class DatabaseConnection
    {
        private readonly string connectionString =
            "Server=localhost;" +
            "Port=3306;" +
            "Database=CateringDB;" +
            "User ID=root;" +
            "Password=;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        public string TestConnection()
        {
            try
            {
                using (MySqlConnection connection = GetConnection())
                {
                    connection.Open();
                    return "Successfully connected to CateringDB!";
                }
            }
            catch (Exception ex)
            {
                return "Connection failed: " + ex.Message;
            }
        }

    }
}
