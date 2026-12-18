
using System;
using System.Collections.Generic;
using System.Globalization;
using MySqlConnector;

namespace CateringDataLogic
{
    public class CateringRepository : ICateringRepository
    {
        private readonly DatabaseConnection database =
            new DatabaseConnection();

        public void SaveOrder(CateringOrder order)
        {
            if (!DateTime.TryParse(order.EventDate, out DateTime eventDate))
                throw new Exception("Invalid event date.");

            if (!int.TryParse(order.NumberOfGuests, out int guests))
                throw new Exception("Invalid number of guests.");

            if (!int.TryParse(order.Quantity, out int quantity))
                throw new Exception("Invalid food quantity.");

            using (MySqlConnection connection = database.GetConnection())
            {
                connection.Open();

                string query = @"
                    INSERT INTO Orders
                    (
                        CustomerName,
                        ContactNumber,
                        EmailAddress,
                        EventType,
                        EventDate,
                        NumberOfGuests,
                        FoodOrder,
                        Quantity,
                        EventLocation,
                        AdditionalInstructions,
                        OrderStatus
                    )
                    VALUES
                    (
                        @CustomerName,
                        @ContactNumber,
                        @EmailAddress,
                        @EventType,
                        @EventDate,
                        @NumberOfGuests,
                        @FoodOrder,
                        @Quantity,
                        @EventLocation,
                        @AdditionalInstructions,
                        @OrderStatus
                    );

                    SELECT LAST_INSERT_ID();";

                using (MySqlCommand command =
                    new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@CustomerName", order.CustomerName);

                    command.Parameters.AddWithValue(
                        "@ContactNumber", order.ContactNumber);

                    command.Parameters.AddWithValue(
                        "@EmailAddress", order.EmailAddress);

                    command.Parameters.AddWithValue(
                        "@EventType", order.EventType);

                    command.Parameters.Add("@EventDate",
                        MySqlDbType.Date).Value = eventDate.Date;

                    command.Parameters.AddWithValue(
                        "@NumberOfGuests", guests);

                    command.Parameters.AddWithValue(
                        "@FoodOrder", order.FoodOrder);

                    command.Parameters.AddWithValue(
                        "@Quantity", quantity);

                    command.Parameters.AddWithValue(
                        "@EventLocation", order.EventLocation);

                    command.Parameters.AddWithValue(
                        "@AdditionalInstructions",
                        order.AdditionalInstructions ?? "");

                    command.Parameters.AddWithValue(
                        "@OrderStatus", order.OrderStatus);

                    order.OrderId = Convert.ToInt32(
                        command.ExecuteScalar());
                }
            }
        }

        public List<CateringOrder> GetOrders()
        {
            List<CateringOrder> orders = new List<CateringOrder>();

            using (MySqlConnection connection = database.GetConnection())
            {
                connection.Open();

                string query = "SELECT * FROM Orders ORDER BY OrderId";

                using (MySqlCommand command =
                    new MySqlCommand(query, connection))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            CateringOrder order = new CateringOrder();

                            order.OrderId = Convert.ToInt32(
                                reader["OrderId"]);

                            order.CustomerName = Convert.ToString(
                                reader["CustomerName"]) ?? "";

                            order.ContactNumber = Convert.ToString(
                                reader["ContactNumber"]) ?? "";

                            order.EmailAddress = Convert.ToString(
                                reader["EmailAddress"]) ?? "";

                            order.EventType = Convert.ToString(
                                reader["EventType"]) ?? "";

                            order.EventDate = Convert.ToDateTime(
                                reader["EventDate"]).ToString(
                                    "MMMM dd, yyyy");

                            order.NumberOfGuests = Convert.ToString(
                                reader["NumberOfGuests"]) ?? "";

                            order.FoodOrder = Convert.ToString(
                                reader["FoodOrder"]) ?? "";

                            order.Quantity = Convert.ToString(
                                reader["Quantity"]) ?? "";

                            order.EventLocation = Convert.ToString(
                                reader["EventLocation"]) ?? "";

                            order.AdditionalInstructions =
                                Convert.ToString(
                                    reader["AdditionalInstructions"]) ?? "";

                            order.OrderStatus = Convert.ToString(
                                reader["OrderStatus"]) ?? "Pending";

                            orders.Add(order);
                        }
                    }
                }
            }

            return orders;
        }

        public void UpdateOrder(CateringOrder order)
        {
            if (!DateTime.TryParse(order.EventDate, out DateTime eventDate))
                throw new Exception("Invalid event date.");

            if (!int.TryParse(order.NumberOfGuests, out int guests))
                throw new Exception("Invalid number of guests.");

            if (!int.TryParse(order.Quantity, out int quantity))
                throw new Exception("Invalid food quantity.");

            using (MySqlConnection connection = database.GetConnection())
            {
                connection.Open();

                string query = @"
                    UPDATE Orders SET
                        CustomerName = @CustomerName,
                        ContactNumber = @ContactNumber,
                        EmailAddress = @EmailAddress,
                        EventType = @EventType,
                        EventDate = @EventDate,
                        NumberOfGuests = @NumberOfGuests,
                        FoodOrder = @FoodOrder,
                        Quantity = @Quantity,
                        EventLocation = @EventLocation,
                        AdditionalInstructions = @AdditionalInstructions,
                        OrderStatus = @OrderStatus
                    WHERE OrderId = @OrderId";

                using (MySqlCommand command =
                    new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@CustomerName", order.CustomerName);

                    command.Parameters.AddWithValue(
                        "@ContactNumber", order.ContactNumber);

                    command.Parameters.AddWithValue(
                        "@EmailAddress", order.EmailAddress);

                    command.Parameters.AddWithValue(
                        "@EventType", order.EventType);

                    command.Parameters.Add("@EventDate",
                        MySqlDbType.Date).Value = eventDate.Date;

                    command.Parameters.AddWithValue(
                        "@NumberOfGuests", guests);

                    command.Parameters.AddWithValue(
                        "@FoodOrder", order.FoodOrder);

                    command.Parameters.AddWithValue(
                        "@Quantity", quantity);

                    command.Parameters.AddWithValue(
                        "@EventLocation", order.EventLocation);

                    command.Parameters.AddWithValue(
                        "@AdditionalInstructions",
                        order.AdditionalInstructions ?? "");

                    command.Parameters.AddWithValue(
                        "@OrderStatus", order.OrderStatus);

                    command.Parameters.AddWithValue(
                        "@OrderId", order.OrderId);

                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
