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
    public class TransactionDAL
    {
        //string constr = "server=.;database=walletdb;uid=sa;pwd=123;trustservercertificate=true";
        private static string constr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        public int Add(Transaction t)
        {
            SqlConnection conn = new SqlConnection(constr);
            string sql = "insert into Transactions(WalletId,Amount,Note,HappenedTime) values (@wid,@amount,@note,@time)";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@wid", SqlDbType.Int).Value = t.WalletId;
            cmd.Parameters.Add("@amount", SqlDbType.Decimal).Value = t.Amount;
            cmd.Parameters.Add("@note", SqlDbType.NVarChar,20).Value = t.Note;
            cmd.Parameters.Add("@time", SqlDbType.Date).Value = t.HappenedTime.Date;
            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result;
        }
        public int Update(Transaction t)
        {
            SqlConnection conn = new SqlConnection(constr);
            string sql = "UPDATE Transactions SET Amount = @amount, Note = @note, HappenedTime = @time WHERE TransactionId = @tid";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@tid", SqlDbType.Int).Value = t.TransactionId;
            cmd.Parameters.Add("@amount", SqlDbType.Decimal).Value = t.Amount;
            cmd.Parameters.Add("@note", SqlDbType.NVarChar, 200).Value = t.Note ?? (object)DBNull.Value;
            cmd.Parameters.Add("@time", SqlDbType.Date).Value = t.HappenedTime.Date;
            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result;
        }
        public int Delete(int transactionId)
        {
            SqlConnection conn = new SqlConnection(constr);
            string sql = "DELETE FROM Transactions WHERE TransactionId = @tid";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@tid", SqlDbType.Int).Value = transactionId;
            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result;
        }
        public List<Transaction> GetTransactions(int walletId)
        {
            SqlConnection conn = new SqlConnection(constr);
            List<Transaction> list = new List<Transaction>();
            string sql = "SELECT TransactionId, WalletId, Amount, Note, HappenedTime FROM Transactions WHERE WalletId = @wid ORDER BY HappenedTime DESC, TransactionId DESC";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@wid", SqlDbType.Int).Value = walletId;
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Transaction t = new Transaction
                {
                    TransactionId = reader.GetInt32(0),
                    WalletId = reader.GetInt32(1),
                    Amount = reader.GetDecimal(2),
                    Note = reader.IsDBNull(3) ? null : reader.GetString(3),
                    HappenedTime = reader.GetDateTime(4)
                };
                list.Add(t);
            }
            reader.Close();
            conn.Close();
            return list;
        }
        public Transaction GetTransactionById(int transactionId)
        {
            SqlConnection conn = new SqlConnection(constr);
            string sql = "SELECT TransactionId, WalletId, Amount, Note, HappenedTime FROM Transactions WHERE TransactionId = @tid";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@tid", SqlDbType.Int).Value = transactionId;
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            Transaction t = null;
            if (reader.Read())
            {
                t = new Transaction
                {
                    TransactionId = reader.GetInt32(0),
                    WalletId = reader.GetInt32(1),
                    Amount = reader.GetDecimal(2),
                    Note = reader.IsDBNull(3) ? null : reader.GetString(3),
                    HappenedTime = reader.GetDateTime(4)
                };
            }
            reader.Close();
            conn.Close();
            return t;
        }
        //带事务的重载版本
        public Transaction GetTransactionById(int transactionId, SqlConnection conn, SqlTransaction trans)
        {
            string sql = "SELECT TransactionId, WalletId, Amount, Note, HappenedTime FROM Transactions WHERE TransactionId = @tid";
            using (SqlCommand cmd = new SqlCommand(sql, conn, trans))
            {
                cmd.Parameters.Add("@tid", SqlDbType.Int).Value = transactionId;
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Transaction
                        {
                            TransactionId = reader.GetInt32(0),
                            WalletId = reader.GetInt32(1),
                            Amount = reader.GetDecimal(2),
                            Note = reader.IsDBNull(3) ? null : reader.GetString(3),
                            HappenedTime = reader.GetDateTime(4)
                        };
                    }
                    return null;
                }
            }
        }
        // 插入（带事务）
        public int Add(Transaction t, SqlConnection conn, SqlTransaction trans)
        {
            string sql = "INSERT INTO Transactions (WalletId, Amount, Note, HappenedTime) VALUES (@wid, @amount, @note, @time)";
            using (SqlCommand cmd = new SqlCommand(sql, conn, trans))
            {
                cmd.Parameters.Add("@wid", SqlDbType.Int).Value = t.WalletId;
                cmd.Parameters.Add("@amount", SqlDbType.Decimal).Value = t.Amount;
                cmd.Parameters.Add("@note", SqlDbType.NVarChar, 200).Value = t.Note ?? (object)DBNull.Value;
                cmd.Parameters.Add("@time", SqlDbType.Date).Value = t.HappenedTime.Date;
                return cmd.ExecuteNonQuery();
            }
        }

        // 更新（带事务）
        public int Update(Transaction t, SqlConnection conn, SqlTransaction trans)
        {
            string sql = "UPDATE Transactions SET Amount = @amount, Note = @note, HappenedTime = @time WHERE TransactionId = @tid";
            using (SqlCommand cmd = new SqlCommand(sql, conn, trans))
            {
                cmd.Parameters.Add("@tid", SqlDbType.Int).Value = t.TransactionId;
                cmd.Parameters.Add("@amount", SqlDbType.Decimal).Value = t.Amount;
                cmd.Parameters.Add("@note", SqlDbType.NVarChar, 200).Value = t.Note ?? (object)DBNull.Value;
                cmd.Parameters.Add("@time", SqlDbType.Date).Value = t.HappenedTime.Date;
                return cmd.ExecuteNonQuery();
            }
        }

        // 删除（带事务）
        public int Delete(int transactionId, SqlConnection conn, SqlTransaction trans)
        {
            string sql = "DELETE FROM Transactions WHERE TransactionId = @tid";
            using (SqlCommand cmd = new SqlCommand(sql, conn, trans))
            {
                cmd.Parameters.Add("@tid", SqlDbType.Int).Value = transactionId;
                return cmd.ExecuteNonQuery();
            }
        }

        // 根据ID获取（带连接，用于事务中）
        public Transaction GetTransactionById(int transactionId, SqlConnection conn)
        {
            string sql = "SELECT TransactionId, WalletId, Amount, Note, HappenedTime FROM Transactions WHERE TransactionId = @tid";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@tid", SqlDbType.Int).Value = transactionId;
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Transaction
                        {
                            TransactionId = reader.GetInt32(0),
                            WalletId = reader.GetInt32(1),
                            Amount = reader.GetDecimal(2),
                            Note = reader.IsDBNull(3) ? null : reader.GetString(3),
                            HappenedTime = reader.GetDateTime(4)
                        };
                    }
                    return null;
                }
            }
        }
    }
}
