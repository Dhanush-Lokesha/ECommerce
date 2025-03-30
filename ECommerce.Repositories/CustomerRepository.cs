using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ECommerce.Domain.Entities;
using Microsoft.Data.SqlClient;
using ECommerce.Domain.IRepositories;

namespace ECommerce.Repositories
{
    public class CustomerRepository:ICustomerRepository
    {
        private readonly string _connectionString;  

        public CustomerRepository(string connectionstring)
        {
            _connectionString = connectionstring;
        }
        // add query
        public void AddonCustomer(Customer customer)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "INSERT INTO Customers (Name, Email, PhoneNumber, Address) VALUES (@name, @email, @phoneNumber, @address)";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Name", customer.Name);
                    command.Parameters.AddWithValue("@Email", customer.Email);
                    command.Parameters.AddWithValue("@PhoneNumber", customer.PhoneNumber);
                    command.Parameters.AddWithValue("@Address", customer.Address);

                    command.ExecuteNonQuery();
                    connection.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        // view all_ query 
        public IEnumerable<Customer> GetAllCustomers()
        {
            var customers = new List<Customer>();
            SqlConnection connection = new SqlConnection(_connectionString);

            connection.Open();
            string query = "SELECT *  FROM Customers WHERE IsDeleted = 0";
            SqlCommand command = new SqlCommand(query, connection);
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    customers.Add(new Customer
                    {
                        CustomerId = (int)reader["CustomerID"],
                        Name = (string)reader["Name"],
                        Email = (string)reader["Email"],
                        PhoneNumber = (long)reader["PhoneNumber"],
                        Address = (string)reader["Address"]
                    });


                }
            }
            return customers;
        }



        //validation
        public int ValidateCustomer(int customerId)
        {
            SqlConnection connection = new SqlConnection(_connectionString);

            connection.Open();
            SqlCommand command = new SqlCommand("SELECT COUNT(1) FROM Customers WHERE CustomerID = @CustomerID AND IsDeleted = 0", connection);
            command.Parameters.AddWithValue("@customerId", customerId);
            int Count = (int)command.ExecuteScalar();
            return Count;
        }


        //edit query
        public void UpdateCustomer(Customer customer)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "UPDATE Customers SET Name = @Name, Email = @Email, Phone_number = @PhoneNumber, Address = @Address WHERE CustomerID = @CustomerId";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@CustomerId", customer.CustomerId);
                    command.Parameters.AddWithValue("@Name", customer.Name);
                    command.Parameters.AddWithValue("@Email", customer.Email);
                    command.Parameters.AddWithValue("@PhoneNumber", customer.PhoneNumber);
                    command.Parameters.AddWithValue("@Address", customer.Address);

                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        //delete query
        public void DeleteCustomer(int customerId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "UPDATE Customers SET IsDeleted = 1 WHERE CustomerID = @CustomerId;"; //or is_deleted = 1
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@CustomerId", customerId);


                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }
    }
}
