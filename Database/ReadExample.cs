using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace Database
{
    class ReadExample
    {
        public static void Main()
        {
            string connectionString =
                "server=localhost;database=Bca;uid=root;pwd=223456;";

            string query = "SELECT * FROM Students";

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    DataSet dataSet = new DataSet();

                    MySqlDataAdapter adapter =
                        new MySqlDataAdapter(query, connection);

                    adapter.Fill(dataSet, "Students");

                    foreach (DataRow row in dataSet.Tables["Students"].Rows)
                    {
                        int studentId = Convert.ToInt32(row["StudentId"]);
                        string studentName =
                            row["FirstName"].ToString() + " " +
                            row["LastName"].ToString();

                        string studentAddress =
                            row["Address"].ToString();

                        Console.WriteLine(
                            $"ID: {studentId}, Name: {studentName}, Address: {studentAddress}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.ReadKey();
        }
    }
}