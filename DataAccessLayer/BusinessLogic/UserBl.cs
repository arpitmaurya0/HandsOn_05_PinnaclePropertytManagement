using DataAccessLayer.IRepository;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.BusinessLogic
{
    public class UserBl : IUser
    {
        public readonly AppDb _db;
        public UserBl  (AppDb db)
        {
            _db = db;
        }

        public async Task<bool> AddUserDetail(UserDetail userDetail)
        {
            await _db.Users.AddAsync(userDetail);
            var res =  await _db.SaveChangesAsync();
            if(res > 0)
            {
                return true;
            }
            return false;
        }

        public async Task<bool> EditUserDetail(UserDetail userDetail)
        {
            _db.Users.Update(userDetail);
            var res = await _db.SaveChangesAsync();
            if (res > 0)
            {
                return true;
            }
            return false;
        }

        public async Task<UserDetail> GetUser(int Id)
        {
            return await _db.Users.FindAsync(Id);
        }

        public async Task<List<UserDetail>> GetAllUsers()
        {
            return await _db.Users.AsNoTracking().ToListAsync();
        }
    }
}
