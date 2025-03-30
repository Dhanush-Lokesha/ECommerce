using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ECommerce.Domain.Entities;
using Microsoft.Data.SqlClient;
using ECommerce.Domain.IRepositories;
using System.Diagnostics.Contracts;

namespace ECommerce.Repositories
{
    public class OrderRepository:IOrderRepository
    {
        private readonly string _connectionString;

       public OrderRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        //add
        public void AddOrder(Order order)
        {
            try
            {

                SqlConnection connection = new SqlConnection(_connectionString);

                connection.Open();

                string query2 = "INSERT INTO Orders (CustomerId, ProductId, ProductQuantity, TotalPrice) VALUES (@CustomerId, @ProductId, @productQuantity, @TotalPrice)";
                SqlCommand command2 = new SqlCommand(query2, connection);

                command2.Parameters.AddWithValue("@CustomerID", order.CustomerId);
                command2.Parameters.AddWithValue("@ProductID", order.ProductId);
                command2.Parameters.AddWithValue("@productQuantity", order.ProductQuantity);
                command2.Parameters.AddWithValue("@TotalPrice", order.TotalPrice);

                command2.ExecuteNonQuery();


            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error:" + ex.Message);
            }
        }

        //validationof OrderId
        public int ValidateOrderId(int orderId)
        {
            SqlConnection connection = new SqlConnection(_connectionString);

            connection.Open();
            SqlCommand command = new SqlCommand("SELECT COUNT(1) FROM Orders WHERE OrderID = @OrderId AND IsDeleted = 0", connection);
            command.Parameters.AddWithValue("@OrderId", orderId);
            int Count = (int)command.ExecuteScalar();
            return Count;
        }


        //update


        public void UpdateOrder(Order order)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("UPDATE Orders SET  CustomerID= @customerId, ProductID= @productId, ProductQuantity= @productQuantity, TotalPrice = @TotalPrice WHERE OrderId = @OrderId", connection);

                command.Parameters.AddWithValue("@OrderId", order.OrderId);
                command.Parameters.AddWithValue("@customerId", order.CustomerId);
                command.Parameters.AddWithValue("@ProductId", order.ProductId);
                command.Parameters.AddWithValue("@productQuantity", order.ProductQuantity);
                command.Parameters.AddWithValue("@TotalPrice", order.TotalPrice);


                command.ExecuteNonQuery();
            }
        }
        

        //view
        public IEnumerable<Order> GetAllOrders()
        {
            var orders = new List<Order>();

            SqlConnection connection = new SqlConnection(_connectionString);
            connection.Open();
            string query = "SELECT * FROM Orders where IsDeleted =0";
            SqlCommand command = new SqlCommand(query, connection);
            var reader = command.ExecuteReader();
            while (reader.Read())
            {
                orders.Add(new Order
                {
                    OrderId = (int)reader["OrderID"],
                    CustomerId = (int)reader["CustomerID"],
                    ProductId = (int)reader["ProductID"],
                    ProductQuantity = (int)reader["ProductQuantity"],
                    TotalPrice = (decimal)reader["TotalPrice"]
                });
            }

            return orders;

        }

        //delete
        public void DeleteOrder(int orderId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("DELETE FROM Orders WHERE OrderId = @OrderId", connection);
                command.Parameters.AddWithValue("@OrderId", orderId);

                command.ExecuteNonQuery();
            }
        }
    }
}
