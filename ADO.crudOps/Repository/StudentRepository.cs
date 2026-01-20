using ADO.crudOps.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace ADO.crudOps.Repository
{
    public class StudentRepository : IStudentRepository
    {
        string conn = ConfigurationManager.ConnectionStrings["myconn"].ConnectionString;
        public int CreateStudent(Students s)
        {
            using (SqlConnection con = new SqlConnection(conn))
            {
                con.Open();
                SqlCommand comm = new SqlCommand("INSERT INTO STUDENTS VALUES(@name,@age,@email)", con);
                comm.Parameters.AddWithValue("@name", s.name);
                comm.Parameters.AddWithValue("@age", s.age);
                comm.Parameters.AddWithValue("@email", s.email);
                return comm.ExecuteNonQuery();
               
            }
        }

        public int DeleteStudent(int id)
        {
            using (SqlConnection s = new SqlConnection(conn))
            {
                s.Open();
                SqlCommand comm = new SqlCommand("DELETE FROM Students WHERE studentId=@id ", s);
                //comm.Parameters.AddWithValue("@id",SqlDbType.Int).Value= id;
                comm.Parameters.AddWithValue("@id", id);
                return comm.ExecuteNonQuery();
            }

            }

        public IEnumerable<Students> GetAll()
        {
            using (SqlConnection s = new SqlConnection(conn))
            {
                List<Students> students = new List<Students>();
                s.Open();
                using (SqlCommand comm = new SqlCommand("SELECT * FROM Students", s))
                {
                    SqlDataReader dr = comm.ExecuteReader();
                    while (dr.Read())
                    {

                        students.Add(new Students
                        {
                            studentId = (int)dr["studentId"],
                            name = dr["name"].ToString(),
                            age = (int)dr["age"],
                            email = dr["email"].ToString()
                        });
                    }
                }
                return students;
            }
        }

            public Students GetById(int id)
            {
            using (SqlConnection s = new SqlConnection(conn))
            {
                //List<Students> students = new List<Students>();
                Students students = null;
                s.Open();
                using (SqlCommand comm = new SqlCommand("SELECT * FROM Students WHERE studentId=@id", s))
                {
                    comm.Parameters.AddWithValue("@id",id);
                    using (SqlDataReader dr = comm.ExecuteReader())
                    {
                        while (dr.Read())
                        {

                            students=new Students
                            {
                                studentId = (int)dr["studentId"],
                                name = dr["name"].ToString(),
                                age = (int)dr["age"],
                                email = dr["email"].ToString()
                            };
                        }
                    }
                }
                return students;
            }


        }

            public int UpdateStudent(Students s)
            {
                using (SqlConnection con = new SqlConnection(conn))
                {
                    con.Open();
                    SqlCommand comm = new SqlCommand("UPDATE STUDENTS SET name=@name,age=@age,email=@email WHERE studentId=@studentId", con);
                    comm.Parameters.AddWithValue("@name", s.name);
                    comm.Parameters.AddWithValue("@age", s.age);
                    comm.Parameters.AddWithValue("@email", s.email);
                    comm.Parameters.AddWithValue("@studentId", s.studentId);
                    return comm.ExecuteNonQuery();
                }
            }
        }
    }
