using DataAccessLayer.IRepository;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;

namespace HandsOn_05_PinnaclePropertytManagement.Controllers
{
    public class AdminController : Controller
    {
        public readonly IAdmin _iadmin;
        public readonly IUser _iuser;

        public AdminController(IAdmin iadmin, IUser iuser)
        {
            _iadmin = iadmin;
            _iuser = iuser;
        }

        [HttpGet]
        public async Task<IActionResult> AdminLogin()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AdminLogin(AdminUser data)
        {
            var res = await _iadmin.ValidateAdminUser(data);
            if (res)
            {
                return RedirectToAction("Index");
            }
            else
            {
                ViewData["error"] = "Invalid Email or Password";
                return View();
            }
        }

        public async Task<IActionResult> Index()
        {
            var res = await _iuser.GetAllUsers();
            return View(res);
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int Id)
        {
            var res = await _iuser.GetUser(Id);
            return View(res);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(UserDetail userDetail)
        {
            if (ModelState.IsValid)
            {
                var res = new DataAccessLayer.Models.UserDetail
                {
                    Id = userDetail.Id,
                    FirstName = userDetail.FirstName,
                    LastName = userDetail.LastName,
                    EmailId = userDetail.EmailId,
                    MaxBudget = userDetail.MaxBudget,
                    Phone = userDetail.Phone,
                    Location = userDetail.Location,
                    PropertyType = userDetail.PropertyType,

                };
                var result = await _iuser.EditUserDetail(res);
                if (result)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    return View(userDetail);
                }
            }
            return View(userDetail);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(UserDetail userDetail)
        {
            if (ModelState.IsValid)
            {
                var res = await _iuser.AddUserDetail(userDetail);
                if (res)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    return View(userDetail);
                }
            }
            return View(userDetail);
        }
    }
}
