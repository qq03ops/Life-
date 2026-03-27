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
    public class WalletDAL
    {
        //string constr = "server=.;database=walletdb;uid=sa;pwd=123;trustservercertificate=true";
        private static string constr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        // 添加钱包（WalletId自增，无需手动指定）
        public int Add(Wallet w)
        {
            SqlConnection conn = new SqlConnection(constr);
            string sql = "INSERT INTO Wallets (UserId, Balance) VALUES (@uid, @balance)";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@uid", SqlDbType.Int).Value = w.UserId;
            cmd.Parameters.Add("@balance", SqlDbType.Decimal).Value = w.Balance;
            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result;
        }

        // 更新钱包（可更新UserId和Balance，通常只更新Balance，但保留通用性）
        public int Update(Wallet w)
        {
            SqlConnection conn = new SqlConnection(constr);
            string sql = "UPDATE Wallets SET Balance = @balance WHERE WalletId = @wid";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@wid", SqlDbType.Int).Value = w.WalletId; 
            cmd.Parameters.Add("@balance", SqlDbType.Decimal).Value = w.Balance;
            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result;
        }

        // 删除钱包（谨慎使用，通常不直接删除）
        public int Delete(int walletId)
        {
            SqlConnection conn = new SqlConnection(constr);
            string sql = "DELETE FROM Wallets WHERE WalletId = @wid";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@wid", SqlDbType.Int).Value = walletId;
            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result;
        }

        // 根据用户ID获取钱包（一个用户只有一个钱包）
        public Wallet GetWalletByUserId(int userId)
        {
            SqlConnection conn = new SqlConnection(constr);
            string sql = "SELECT WalletId, UserId, Balance FROM Wallets WHERE UserId = @uid";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@uid", SqlDbType.Int).Value = userId;
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            Wallet w = null;
            if (reader.Read())
            {
                w = new Wallet
                {
                    WalletId = reader.GetInt32(0),
                    UserId = reader.GetInt32(1),
                    Balance = reader.GetDecimal(2)
                };
            }
            reader.Close();
            conn.Close();
            return w;
        }

        // 根据钱包ID获取钱包
        public Wallet GetWalletById(int walletId)
        {
            SqlConnection conn = new SqlConnection(constr);
            string sql = "SELECT WalletId, UserId, Balance FROM Wallets WHERE WalletId = @wid";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@wid", SqlDbType.Int).Value = walletId;
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            Wallet w = null;
            if (reader.Read())
            {
                w = new Wallet
                {
                    WalletId = reader.GetInt32(0),
                    UserId = reader.GetInt32(1),
                    Balance = reader.GetDecimal(2)
                };
            }
            reader.Close();
            conn.Close();
            return w;
        }
        // 根据钱包ID获取（带连接）
        public Wallet GetWalletById(int walletId, SqlConnection conn)
        {
            string sql = "SELECT WalletId, UserId, Balance FROM Wallets WHERE WalletId = @wid";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@wid", SqlDbType.Int).Value = walletId;
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Wallet
                        {
                            WalletId = reader.GetInt32(0),
                            UserId = reader.GetInt32(1),
                            Balance = reader.GetDecimal(2)
                        };
                    }
                    return null;
                }
            }
        }
       // 新增带事务的重载
        public Wallet GetWalletById(int walletId, SqlConnection conn, SqlTransaction trans)
        {
            string sql = "SELECT WalletId, UserId, Balance FROM Wallets WHERE WalletId = @wid";
            using (SqlCommand cmd = new SqlCommand(sql, conn, trans))   // 注意第三个参数传入事务
            {
                cmd.Parameters.Add("@wid", SqlDbType.Int).Value = walletId;
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Wallet
                        {
                            WalletId = reader.GetInt32(0),
                            UserId = reader.GetInt32(1),
                            Balance = reader.GetDecimal(2)
                        };
                    }
                    return null;
                }
            }
        }
        // 更新余额（带事务）
        public int UpdateBalance(int walletId, decimal newBalance, SqlConnection conn, SqlTransaction trans)
        {
            string sql = "UPDATE Wallets SET Balance = @balance WHERE WalletId = @wid";
            using (SqlCommand cmd = new SqlCommand(sql, conn, trans))
            {
                cmd.Parameters.Add("@wid", SqlDbType.Int).Value = walletId;
                cmd.Parameters.Add("@balance", SqlDbType.Decimal).Value = newBalance;
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
