using ENTITY;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class UserDAL
    {
        //string constr = "server=.;database=walletdb;uid=sa;pwd=123;trustservercertificate=true";
        private static string constr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        public int Add(User user)
        {
            SqlConnection conn = new SqlConnection(constr);
            string sql = "insert into Users(UserName,UserPwd) values (@name,@pwd)";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@name", SqlDbType.NVarChar, 10).Value = user.UserName;
            cmd.Parameters.Add("@pwd", SqlDbType.NVarChar, 20).Value = user.UserPwd;
            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result;
        }
        public int Update(User user)
        {
            SqlConnection conn = new SqlConnection(constr);
            string sql = "update Users set UserName = @name,UserPwd = @pwd where UserId = @id";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@name", SqlDbType.NVarChar, 10).Value = user.UserName;
            cmd.Parameters.Add("@pwd", SqlDbType.NVarChar, 20).Value = user.UserPwd;
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = user.UserId;
            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result;
        }
        public int Delete(int userid)
        {
            SqlConnection conn = new SqlConnection(constr);
            string sql = "delete from Users where UserId = @id";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = userid;
            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result;
        }
        public List<User> GetUsers()
        {
            List<User> list = new List<User>();
            SqlConnection conn = new SqlConnection(constr);
            string sql = "select UserId,UserName from Users";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        User user = new User();
                        user.UserId = reader.GetInt32(0);
                        user.UserName = reader.GetString(1);
                        list.Add(user);
                    }
                }
            }
            return list;
        }
        public User GetUserById(int userId)
        {
            using (SqlConnection conn = new SqlConnection(constr))
            {
                string sql = "SELECT UserId, UserName, UserPwd FROM Users WHERE UserId = @id";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = userId;
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                UserId = reader.GetInt32(0),
                                UserName = reader.GetString(1),
                                UserPwd = reader.GetString(2)
                            };
                        }
                        return null;
                    }
                }
            }
        }
        public User GetUserByUserName(string userName)
        {
            using (SqlConnection conn = new SqlConnection(constr))
            {
                string sql = "SELECT UserId, UserName, UserPwd FROM Users WHERE UserName = @UserName";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@UserName", SqlDbType.NVarChar, 10).Value = userName;
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                UserId = reader.GetInt32(0),
                                UserName = reader.GetString(1),
                                UserPwd = reader.GetString(2)
                            };
                        }
                        return null;
                    }
                }
            }
        }
            public int GetUserIdByUserName(string userName)
        {
            SqlConnection conn = new SqlConnection(constr);
            string sql = "SELECT UserId FROM Users WHERE UserName = @name";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@name", SqlDbType.NVarChar).Value = userName;
            conn.Open();
            object result = cmd.ExecuteScalar();
            conn.Close();
            return result == null ? 0 : Convert.ToInt32(result);
        }
    }
    }

