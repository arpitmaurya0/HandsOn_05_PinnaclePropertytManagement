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
    public class AdminBl :IAdmin
    {
        public readonly AppDb _db;
        public AdminBl(AppDb db)
        {
            _db = db;
        }

        public async Task<bool> ValidateAdminUser(AdminUser admin)
        {
            return await _db.AdminUsers.AnyAsync(x=> x.EmailId == admin.EmailId && x.pasword == admin.pasword);
            
        }
    }
}
