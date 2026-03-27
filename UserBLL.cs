using DAL;
using ENTITY;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class UserBLL
    {
        UserDAL dal = new UserDAL();
        public int Add(User user)
        {
            return dal.Add(user);
        }
        public int Update(User user)
        {
            return dal.Update(user);
        }
        public int Delete(int userid)
        {
            return dal.Delete(userid);
        }
        public List<User> GetUsers()
        {
            return dal.GetUsers();
        }
        public User GetUserById(int userId)
        {
            return dal.GetUserById(userId);
        }
        public User GetUserByUserName(string userName)
        {
            return dal.GetUserByUserName(userName);
        }

        public User Login(string userName, string password)
        {
            // 1. 根据用户名获取用户
            User user = dal.GetUserByUserName(userName);
            if (user == null)
                return null;  // 用户名不存在

            // 2. 比对密码（假设数据库存储的是明文密码）
            if (user.UserPwd == password)
                return user;
            else
                return null;
        }
        public bool Register(string userName, string password)
        {
            // 1. 检查用户名是否已存在
            var existing = dal.GetUserByUserName(userName);
            if (existing != null)
                return false;

            // 2. 插入用户（假设密码明文存储，如需哈希可自行修改）
            User user = new User { UserName = userName, UserPwd = password };
            int userRows = dal.Add(user);
            if (userRows == 0) return false;

            // 3. 获取新用户ID
            int userId = dal.GetUserIdByUserName(userName);
            if (userId == 0) return false;

            // 4. 创建钱包，余额为0
            Wallet wallet = new Wallet { UserId = userId, Balance = 0 };
            WalletBLL walletBLL = new WalletBLL();
            int walletRows = walletBLL.Add(wallet);
            return walletRows > 0;
        }
    }
}
