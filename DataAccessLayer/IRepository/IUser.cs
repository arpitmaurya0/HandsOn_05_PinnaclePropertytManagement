using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.IRepository
{
    public interface IUser
    {
        Task <bool> AddUserDetail(UserDetail userDetail);
        Task<bool> EditUserDetail(UserDetail userDetail);
        Task<UserDetail> GetUser(int Id);
        Task <List<UserDetail>> GetAllUsers();
    }
}
