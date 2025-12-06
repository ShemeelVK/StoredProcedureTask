using System;
using System.Data;
using Microsoft.Data.SqlClient;

class Program
{
    static string connectionString = "Server=localhost\\SQLEXPRESS; Database=StudentDB; Trusted_Connection=True; TrustServerCertificate=True;";

    static void Main(string[] args)
    {
        Console.WriteLine("Running all operations");
        GetStudentById();
        InsertStudent();
        GetAllStudents();
        DeleteStudent();
        UpdateStudent();
        Transaction();

        Console.WriteLine("Operations have been successfully executed");
    }

    static void GetStudentById()
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();

            using (SqlCommand cmd = new SqlCommand("GetStudentsByInt", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@id", 2);

                cmd.ExecuteNonQuery();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Console.WriteLine(reader["StudentId"] + " - " + reader["FirstName"] + " - " + reader["Age"]);
                    }
                }
            }
        }
    }

    static void InsertStudent()
    {
        using (SqlConnection conn=new SqlConnection(connectionString))
        {
            conn.Open();

            using (SqlCommand cmd = new SqlCommand("AddStudent", conn))
            {
                cmd.CommandType= CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@FirstName", "New");
                cmd.Parameters.AddWithValue("@LastName", "Person");
                cmd.Parameters.AddWithValue("@Age", 24);

                cmd.ExecuteNonQuery();

                Console.WriteLine("Inserted Succesfully");
            }
        }
    }

    static void GetAllStudents()
    {
        using (SqlConnection conn=new SqlConnection(connectionString))
        {
            conn.Open();

            using (SqlCommand cmd=new SqlCommand("GetAllStudents", conn))
            {
                cmd.CommandType=CommandType.StoredProcedure;

                cmd.ExecuteNonQuery();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    Console.WriteLine("Students List");
                    while (reader.Read())
                    {
                        Console.WriteLine($"{reader["StudentId"]} - {reader["FirstName"]} - {reader["lastName"]} - {reader["Age"]}");
                    }
                }
            }
        }
    }

    static void UpdateStudent()
    {
        using (SqlConnection conn=new SqlConnection(connectionString))
        {
            conn.Open();

            using (SqlCommand cmd=new SqlCommand("UpdateStudent",conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@StudentId", 4);
                cmd.Parameters.AddWithValue("@FirstName", "Updated");
                cmd.Parameters.AddWithValue("@LastName", "Person");
                cmd.Parameters.AddWithValue("@Age", 26);

                cmd.ExecuteNonQuery();

                Console.WriteLine("Updated Succesully");
            }

        }
    }

    static void DeleteStudent()
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();

            using (SqlCommand cmd = new SqlCommand("DeleteStudent",conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@id", 5);

                cmd.ExecuteNonQuery();

                Console.WriteLine("Deleted succesfully");
            }
        }
    }

    static void Transaction()
    {
        string query = " insert into Students values(@FirstName,@LastName,@Age);";
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();

            SqlTransaction transaction = conn.BeginTransaction();
            try
            {
                using (SqlCommand cmd = new SqlCommand(query, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@FirstName", "Transaction");
                    cmd.Parameters.AddWithValue("@LastName", "Update");
                    cmd.Parameters.AddWithValue("@Age", 26);

                    cmd.ExecuteNonQuery();

                    transaction.Commit();
                    Console.WriteLine("Transaction Successfull!!");

                }
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Console.WriteLine("Transaction Failed");
                Console.WriteLine(ex.Message);
            }

        }
    }
 } 