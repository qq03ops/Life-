using DAL;
using ENTITY;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class TransactionBLL
    {
        private static string constr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        TransactionDAL dal = new TransactionDAL();
        public int Add(Transaction t)
        {
            return dal.Add(t);
        }
        public int Update(Transaction t)
        {
            return dal.Update(t);
        }
        public int Delete(int transactionId)
        {
            return dal.Delete(transactionId);
        }
        public List<Transaction> GetTransactions(int walletId)
        {
            return dal.GetTransactions(walletId);
        }
        public Transaction GetTransactionById(int transactionId)
        {
            return dal.GetTransactionById(transactionId);
        }
        //2026.3.25新增根据月份查询交易记录
        public List<Transaction> GetTransactionsByDate(int walletid, int year, int month)
        {
            List<Transaction> list = new List<Transaction>();
            DateTime starttime = new DateTime(year, month, 1);
            DateTime endtime = starttime.AddMonths(1);
            string sql = "SELECT TransactionId, WalletId, Amount, Note, HappenedTime " +
                "from Transactions where WalletId = @walletid and HappenedTime >= @start and " +
                "HappenedTime < @end order by HappenedTime desc,TransactionId desc";
            using (SqlConnection conn = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@walletid", SqlDbType.Int).Value = walletid;
                    cmd.Parameters.Add("@start", SqlDbType.Date).Value = starttime;
                    cmd.Parameters.Add("@end", SqlDbType.Date).Value = endtime;
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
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
                    }
                }
            }
                return list;
            }
        //2026.3.26新增根据年份查询交易记录
        public List<Transaction> GetTransactionsByYear(int walletid,int year)
        {
            //根据传入年份 设定 时间区间
            DateTime startyear = new DateTime(year,1,1);
            DateTime endyear = startyear.AddYears(1);
            List<Transaction> list = new List<Transaction>();
            using(SqlConnection conn = new SqlConnection(constr))
            {
                string sql = "SELECT TransactionId, WalletId, Amount, Note, HappenedTime " +
                "from Transactions where WalletId = @walletid and HappenedTime >= @start and " +
                "HappenedTime < @end order by HappenedTime desc,TransactionId desc";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    cmd.Parameters.Add("@walletid", SqlDbType.Int).Value = walletid;
                    cmd.Parameters.Add("@start", SqlDbType.Date).Value = startyear;
                    cmd.Parameters.Add("@end", SqlDbType.Date).Value = endyear;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while(reader.Read())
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
                    }
                }
                return list;
            }
        }

        //2026.3.25新增统计收入功能（月版）
        public decimal GetIncome(int walletid, int year, int month)
        {
            DateTime starttime = new DateTime(year, month, 1);
            DateTime endtime = starttime.AddMonths(1);
            using (SqlConnection conn = new SqlConnection(constr))
            {
                string sql = "select sum(amount) from Transactions where WalletId = @wid and Amount >0 and HappenedTime >= @start and HappenedTime < @end";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@wid",SqlDbType.Int).Value = walletid;
                    cmd.Parameters.Add("@start", SqlDbType.Date).Value = starttime;
                    cmd.Parameters.Add("@end", SqlDbType.Date).Value = endtime;
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    return result == DBNull.Value ? 0 : Convert.ToDecimal(result);
                }
            }
        }
        //2026.3.25新增统计支出功能(月版)
        public decimal GetExpense(int walletId, int year, int month)
        {
            DateTime start = new DateTime(year, month, 1);
            DateTime end = start.AddMonths(1);
            using (SqlConnection conn = new SqlConnection(constr))
            {
                string sql = "SELECT SUM(ABS(Amount)) FROM Transactions WHERE WalletId = @wid AND Amount < 0 AND HappenedTime >= @start AND HappenedTime < @end";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@wid", SqlDbType.Int).Value = walletId;
                    cmd.Parameters.Add("@start", SqlDbType.Date).Value = start;
                    cmd.Parameters.Add("@end", SqlDbType.Date).Value = end;
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    return result == DBNull.Value ? 0 : Convert.ToDecimal(result);
                }
            }
        }
        //2026.3.25新增统计收入功能(ALL)
        public decimal GetIncome(int walletid)
        {
            using (SqlConnection conn = new SqlConnection(constr))
            {
                string sql = "SELECT SUM(Amount) FROM Transactions WHERE WalletId = @wid AND Amount > 0 ";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@wid", SqlDbType.Int).Value = walletid;
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    return result == DBNull.Value ? 0 : Convert.ToDecimal(result);
                }
            }
        }

        //2026.3.25新增统计支出功能(ALL)
        public decimal GetExpense(int walletId)
        {
           
            using (SqlConnection conn = new SqlConnection(constr))
            {
                string sql = "SELECT SUM(ABS(Amount)) FROM Transactions WHERE WalletId = @wid AND Amount < 0 ";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@wid", SqlDbType.Int).Value = walletId;
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    return result == DBNull.Value ? 0 : Convert.ToDecimal(result);
                }
            }
        }
        //2026.3.26新增统计收入功能（年版）
        public decimal GetIncome(int walletid, int year)
        {
            DateTime startyear = new DateTime(year, 1, 1);
            DateTime endyear = startyear.AddYears(1);
            using (SqlConnection conn = new SqlConnection(constr))
            {
                string sql = "select sum(amount) from Transactions where WalletId = @wid and Amount >0 and HappenedTime >= @start and HappenedTime < @end";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@wid", SqlDbType.Int).Value = walletid;
                    cmd.Parameters.Add("@start", SqlDbType.Date).Value = startyear;
                    cmd.Parameters.Add("@end", SqlDbType.Date).Value = endyear;
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    return result == DBNull.Value ? 0 : Convert.ToDecimal(result);
                }
            }
        }
        //2026.3.26新增统计支出功能(年版)
        public decimal GetExpense(int walletId, int year)
        {
            DateTime startyear = new DateTime(year, 1, 1);
            DateTime endyear = startyear.AddYears(1);
            using (SqlConnection conn = new SqlConnection(constr))
            {
                string sql = "SELECT SUM(ABS(Amount)) FROM Transactions WHERE WalletId = @wid AND Amount < 0 AND HappenedTime >= @start AND HappenedTime < @end";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@wid", SqlDbType.Int).Value = walletId;
                    cmd.Parameters.Add("@start", SqlDbType.Date).Value = startyear;
                    cmd.Parameters.Add("@end", SqlDbType.Date).Value = endyear;
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    return result == DBNull.Value ? 0 : Convert.ToDecimal(result);
                }
            }
        }

    }
}
