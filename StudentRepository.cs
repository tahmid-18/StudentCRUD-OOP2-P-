using System;
using System.Data;
using System.Data.SqlClient;

namespace StudentCRUD
{
    
    public class StudentRepository
    {
        
        private readonly string connectionString =
            @"Data Source=localhost\SQLEXPRESS03;Initial Catalog=StudentDB;Integrated Security=True;TrustServerCertificate=True";

        public DataTable GetAll()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Students", con))
            {
                DataTable table = new DataTable();
                da.Fill(table);
                return table;
            }
        }

        
        public void Add(Student s)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO Students (Name, Email, Phone, Department) VALUES (@Name, @Email, @Phone, @Department)", con))
            {
                cmd.Parameters.AddWithValue("@Name", s.Name);
                cmd.Parameters.AddWithValue("@Email", s.Email);
                cmd.Parameters.AddWithValue("@Phone", s.Phone);
                cmd.Parameters.AddWithValue("@Department", s.Department);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        
        public void Update(Student s)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE Students SET Name=@Name, Email=@Email, Phone=@Phone, Department=@Department WHERE Id=@Id", con))
            {
                cmd.Parameters.AddWithValue("@Id", s.Id);
                cmd.Parameters.AddWithValue("@Name", s.Name);
                cmd.Parameters.AddWithValue("@Email", s.Email);
                cmd.Parameters.AddWithValue("@Phone", s.Phone);
                cmd.Parameters.AddWithValue("@Department", s.Department);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        
        public void Delete(int id)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM Students WHERE Id=@Id", con))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}