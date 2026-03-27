using DAL;
using ENTITY;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class WalletBLL
    {
        private WalletDAL walletDal = new WalletDAL();
        private TransactionDAL transDal = new TransactionDAL();
        // 连接字符串与 DAL 保持一致（后续可改为从配置读取）
        // private string connStr = "server=.;database=walletdb;uid=sa;pwd=123;trustservercertificate=true";
        // 在 WalletBLL 类顶部添加 using System.Configuration;
        private static string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        public int Add(Wallet w)
        {
            return walletDal.Add(w);
        }

        // 更新钱包（可更新UserId和Balance，通常只更新Balance，但保留通用性）
        public int Update(Wallet w)
        {
            return walletDal.Update(w);
        }

        // 删除钱包（谨慎使用，通常不直接删除）
        public int Delete(int walletId)
        {
            return walletDal.Delete(walletId);
        }

        // 根据用户ID获取钱包（一个用户只有一个钱包）
        public Wallet GetWalletByUserId(int userId)
        {
            return walletDal.GetWalletByUserId(userId);
        }

        // 根据钱包ID获取钱包
        public Wallet GetWalletById(int walletId)
        {
            return walletDal.GetWalletById(walletId);
        }
        /// <summary>
        /// 记录一笔交易（支持正负数：支出为负数，收入为正数）
        /// </summary>
        public bool AddExpense(int walletId, decimal amount, string note, DateTime happenedTime)
        {
            if (amount == 0)
                throw new ArgumentException("金额不能为零");

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        // 获取当前钱包
                        Wallet wallet = walletDal.GetWalletById(walletId, conn, trans);   // 传入事务
                        if (wallet == null)
                            throw new Exception("钱包不存在");

                        // 插入交易记录
                        Transaction t = new Transaction
                        {
                            WalletId = walletId,
                            Amount = amount,          // 直接存储原值（正负均可）
                            Note = note,
                            HappenedTime = happenedTime
                        };
                        int rows = transDal.Add(t, conn, trans);
                        if (rows == 0)
                            throw new Exception("插入交易失败");

                        // 更新余额：直接加上金额（收入为正，支出为负）
                        decimal newBalance = wallet.Balance + amount;
                        rows = walletDal.UpdateBalance(walletId, newBalance, conn, trans);
                        if (rows == 0)
                            throw new Exception("更新余额失败");

                        trans.Commit();
                        return true;
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        ///<summary>
        /// 修改一笔支出记录（更新交易 + 调整余额）
        /// </summary>
        public bool UpdateExpense(int transactionId, decimal newAmount, string newNote, DateTime newHappenedTime)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        // 获取原交易记录
                        Transaction oldTrans = transDal.GetTransactionById(transactionId, conn,trans);
                        if (oldTrans == null)
                            throw new Exception("交易记录不存在");
                        // 获取钱包
                        Wallet wallet = walletDal.GetWalletById(oldTrans.WalletId, conn,trans);
                        if (wallet == null)
                            throw new Exception("钱包不存在");

                        // 更新交易
                        Transaction newTrans = new Transaction
                        {
                            TransactionId = transactionId,
                            WalletId = oldTrans.WalletId,
                            Amount = newAmount,
                            Note = newNote,
                            HappenedTime = newHappenedTime
                        };
                        int rows = transDal.Update(newTrans, conn, trans);
                        if (rows == 0)
                            throw new Exception("更新交易失败");

                        // 调整余额
                        decimal newBalance = wallet.Balance - oldTrans.Amount + newAmount;
                        rows = walletDal.UpdateBalance(wallet.WalletId, newBalance, conn, trans);
                        if (rows == 0)
                            throw new Exception("更新余额失败");

                        trans.Commit();
                        return true;
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// 删除一笔支出记录（删除交易 + 恢复余额）
        /// </summary>
        public bool DeleteExpense(int transactionId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        // 获取原交易记录
                        Transaction oldTrans = transDal.GetTransactionById(transactionId, conn,trans);
                        if (oldTrans == null)
                            throw new Exception("交易记录不存在");
                        // 获取钱包
                        Wallet wallet = walletDal.GetWalletById(oldTrans.WalletId, conn, trans);
                        if (wallet == null)
                            throw new Exception("钱包不存在");

                        // 删除交易
                        int rows = transDal.Delete(transactionId, conn, trans);
                        if (rows == 0)
                            throw new Exception("删除交易失败");

                        // 恢复余额
                        decimal newBalance = wallet.Balance - oldTrans.Amount;
                        rows = walletDal.UpdateBalance(wallet.WalletId, newBalance, conn, trans);
                        if (rows == 0)
                            throw new Exception("更新余额失败");

                        trans.Commit();
                        return true;
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
