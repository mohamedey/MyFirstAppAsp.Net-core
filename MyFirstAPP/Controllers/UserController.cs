using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Abstractions;
using MyFirstAPP.DAL;
using DAL.Entities;
using MyFirstAPP.DAL.Services;
using MyFirstAPP.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace MyFirstAPP.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserService _service;

        public UserController(IUserService userService)
        {
            _service = userService;
        }

        public IActionResult Index()
        {
            var query = _service.GetAll();
            var models = query.ToList();
            return View(models);
        }

        // لعرض صفحة القراءة
        [HttpGet] //هذا الوسم يخبر ASP.NET Core بأن الدالة التي تليه هي Action Method ستُستخدم لمعالجة طلبات GET القادمة إلى هذا المسار.
        public IActionResult Create()
        {
            var model = new UserModel();
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(UserModel model)
        {
            if (ModelState.IsValid)
            {
                User newUser = new User
                {
                    Id = model.Id, // تأكد من توفير Id إذا كنت تستخدمه
                    Username = model.Username,
                    Password = model.Password, // تأكد من تشفير كلمة المرور هنا
                    Email = model.Email,
                    MobileNo = model.MobileNo
                };
                bool result = _service.Create(newUser);
                if (result == false)
                {
                    TempData["ErrorMessage"] = "حدث خطأ أثناء إنشاء المستخدم. يرجى المحاولة مرة أخرى.";
                    return View(model);
                }
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // لعرض صفحة تعديل بيانات المستخدم
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            //FirstOrDefault : يبحث عن اول عنصر يتطابق مع id  اذا ما لقا برجع null
            // LINQ
            var entity = _service.GetById(id); // lambda
            if (entity == null)
            {
                return BadRequest();
            }
            var model = new UserModel
            {
                Id = entity.Id,
                Username = entity.Username,
                Password = "", //entity.Password,
                Email = entity.Email,
                MobileNo = entity.MobileNo
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(UserModel model)
        {
            var entity = _service.GetById(model.Id);
            if (entity == null)
            {
                return BadRequest();
            }
            entity.Username = model.Username;
            entity.Email = model.Email;
            entity.MobileNo = model.MobileNo;
            if (string.IsNullOrEmpty(model.Password) == false) //إذا كانت كلمة المرور فارغة، سيتم الاحتفاظ بالقيمة القديمة
            {
                entity.Password = model.Password;
            }
            var result = _service.Update(entity);
            if (result == false)
            {
                return View(model);
            }
            return RedirectToAction("Index");
        }

        // لعرض صفحة تأكيد الحذف
        // إظهار تفاصيل المستخدم الذي سيتم حذفه
        [HttpPost]
        public IActionResult Delete(int? id)
        {
            var result = _service.Delete(id);
            if (result == false)
            {
                return BadRequest();
            }
            return Ok(); 
        }

        [HttpGet]
        public IActionResult Details(int? id)
        {
            var entity = _service.GetById(id); // lambda
            if (entity == null)
            {
                return BadRequest();
            }
            var model = new UserModel
            {
                Id = entity.Id,
                Username = entity.Username,
                Password = "", //entity.Password,
                Email = entity.Email,
                MobileNo = entity.MobileNo
            };
            return View(model);
        }

        [HttpGet]
        public IActionResult GetData(int? page = 1, int? pageSize = 20)
        {
            if (page == null || pageSize == null)
            {
                return BadRequest();
            }
            var customers = _service.GetAll()
                .Skip((page.Value - 1) * pageSize.Value)
                .Take(pageSize.Value)
                .ToList();

            // حساب إجمالي عدد السجلات
            int totalRecords = _service.GetAll().Count();
            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize.Value);

            var result = new
            {
                records = customers,
                totalPages = totalPages
            };
            return Json(result);
        }

    }
}