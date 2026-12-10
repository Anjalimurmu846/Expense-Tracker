
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace ExpenseTracker
{
    public class DatabaseHelper
    {
        private static string connectionString =
            ConfigurationManager.ConnectionStrings["ExpenseTrackerDB"].ConnectionString;

        public static void SaveTransaction(Transaction transaction)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Transactions
                (UserID, Type, Amount, Category, TransactionDate, Description)
                VALUES
                (@UserID, @Type, @Amount, @Category, @Date, @Description)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserID", transaction.UserID);
                    command.Parameters.AddWithValue("@Type", transaction.Type);
                    command.Parameters.AddWithValue("@Amount", transaction.Amount);
                    command.Parameters.AddWithValue("@Category", transaction.Category);
                    command.Parameters.AddWithValue("@Date", transaction.Date);
                    command.Parameters.AddWithValue("@Description", transaction.Description);

                    connection.Open();

                   // MessageBox.Show(
                      //  "User ID being saved: " + transaction.UserID +
                      //  "\nDatabase: " + connection.Database
                   // );

                    command.ExecuteNonQuery();
                }
            }
        } // SaveTransaction ends here



        public static List<Transaction> GetTransactions(int userID)
        {
            List<Transaction> transactions = new List<Transaction>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"SELECT UserID, Type, Amount, Category,
                         TransactionDate, Description
                         FROM Transactions
                         WHERE UserID = @UserID
                         ORDER BY TransactionDate DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserID", userID);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Transaction transaction = new Transaction();

                            transaction.UserID = Convert.ToInt32(reader["UserID"]);
                            transaction.Type = reader["Type"].ToString();
                            transaction.Amount = Convert.ToDecimal(reader["Amount"]);
                            transaction.Category = reader["Category"].ToString();
                            transaction.Date = Convert.ToDateTime(reader["TransactionDate"]);
                            transaction.Description = reader["Description"].ToString();

                            transactions.Add(transaction);
                        }
                    }
                }
            }

            return transactions;
        }
        // GetTransactions ends here


        public static bool RegisterUser(string username, string password)
        {
            string passwordHash = PasswordHelper.HashPassword(password);

            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Users
                         (Username, PasswordHash)
                         VALUES (@Username, @PasswordHash)";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@PasswordHash", passwordHash);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }

            return true;
        }


        public static bool ValidateUser(string username, string password)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"SELECT PasswordHash
                         FROM Users
                         WHERE LTRIM(RTRIM(Username)) = @Username";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Username", username.Trim());

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                    {
                        MessageBox.Show("Username not found in database.");
                        return false;
                    }

                    string storedHash = result.ToString();

                    bool valid = PasswordHelper.VerifyPassword(password, storedHash);

                    if (!valid)
                    {
                        MessageBox.Show("Username found, but password verification failed.");
                    }

                    return valid;
                }
            }
        }


        public static int GetUserID(string username)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT UserID FROM Users WHERE Username = @Username";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Username", username);

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result == null)
                    {
                        return 0;
                    }

                    return Convert.ToInt32(result);
                }
            }
        }


        public static bool VerifyPassword(string password, string storedHash)
        {
            string[] parts = storedHash.Split('.');

            if (parts.Length != 2)
            {
                return false;
            }

            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] originalHash = Convert.FromBase64String(parts[1]);

            using (var pbkdf2 = new Rfc2898DeriveBytes(
                password, salt, 100000))
            {
                byte[] enteredHash = pbkdf2.GetBytes(32);

                if (enteredHash.Length != originalHash.Length)
                {
                    return false;
                }

                int difference = 0;

                for (int i = 0; i < enteredHash.Length; i++)
                {
                    difference |= enteredHash[i] ^ originalHash[i];
                }

                return difference == 0;
            }
        }

    } // DatabaseHelper class ends here

} // namespace ends here
