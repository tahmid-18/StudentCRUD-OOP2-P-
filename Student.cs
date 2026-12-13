using System;
using System.Data;
using System.Data.SqlClient;

namespace StudentCRUD
{
    
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Department { get; set; }
    }
}