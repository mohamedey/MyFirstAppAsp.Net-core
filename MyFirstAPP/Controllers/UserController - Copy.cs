//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using MyFirstAPP.DAL;
//using MyFirstAPP.DAL.Entities;
//using MyFirstAPP.DAL.Services;
//using MyFirstAPP.Models;
//using System;
//using System.Collections.Generic;
//using System.Diagnostics;
//using System.Linq;

//namespace MyFirstAPP.Controllers
//{
//    public class UserController : Controller
//    {
//        private readonly IUserService _service;

//        private readonly DbCtx _context; // _context :هذا ثابت عشان ما اخلي حدا يستدعي و يعدل عليه فثط الي بقدر يعدل عليه هو controler
//        private readonly DbSet<User> Table_Users;

//        public UserController(
//            IUserService userService, 
//            DbCtx context)
//        {
//            _service = userService;
//            _context = context;
//            Table_Users = _context.Users;
//        }

//        public IActionResult Index()
//        {
//            var userList = new List<User>();
//            try
//            {
//                // مهم
//                // بروح بنفذ في قاعدة البيانات ثم لما يرجع respone  بحول البانات الي رجع لل List
//                userList = Table_Users.ToList();
//                return View(userList);

//                //  var models = S_Users.Users;
//                //return View(models);
//            }
//            catch (Exception)
//            {
//            }
//            return View(userList);
//        }

//        // لعرض صفحة القراءة
//        [HttpGet] //هذا الوسم يخبر ASP.NET Core بأن الدالة التي تليه هي Action Method ستُستخدم لمعالجة طلبات GET القادمة إلى هذا المسار.

//        public IActionResult Create()
//        {
//            var model = new UserModel();
//            return View(model);
//        }
//        [HttpPost]
//        public IActionResult Create(UserModel model)
//        {
//            if (ModelState.IsValid)
//            {
//                User newUser = new User
//                {
//                    Id = model.Id, // تأكد من توفير Id إذا كنت تستخدمه
//                    Username = model.Username,
//                    Password = model.Password, // تأكد من تشفير كلمة المرور هنا
//                    Email = model.Email,
//                    MobileNo = model.MobileNo
//                };

//                // إضافة المستخدم إلى Table_Users
//                Table_Users.Add(newUser);

//                // حفظ التغييرات في قاعدة البيانات إذا كنت تستخدم DbContext
//                _context.SaveChanges(); // تأكد من أن _context هو DbContext الخاص بك

//                return RedirectToAction("Index");
//            }

//            return View(model); 
//        }

//        // لعرض صفحة تعديل بيانات المستخدم
//        [HttpGet]
//        public IActionResult Edit(int id)
//        {
//            //FirstOrDefault : يبحث عن اول عنصر يتطابق مع id  اذا ما لقا برجع null
//            // LINQ
//            User entity = Table_Users.FirstOrDefault(a => a.Id == id); // lambda
//            var model = new UserModel
//            {
//                Id = entity.Id,
//                Username = entity.Username,
//                Password = "", //entity.Password,
//                Email = entity.Email,
//                MobileNo = entity.MobileNo
//            };
//            return View(model);
//        }

//        [HttpPost]
//        public IActionResult Edit(UserModel model)
//        {
//            var entity = S_Users.Users.FirstOrDefault(a => a.Id == model.Id);
//            if (entity == null)
//            {
//                return BadRequest(ModelState); 
//            }
//            entity.Username = model.Username;
//            entity.Email = model.Email;
//            entity.MobileNo = model.MobileNo;
//            if (string.IsNullOrEmpty(model.Password) == false) //إذا كانت كلمة المرور فارغة، سيتم الاحتفاظ بالقيمة القديمة
//            {
//                entity.Password = model.Password;
//            }

//            return RedirectToAction("Index");
//        }

//        // لعرض صفحة تأكيد الحذف
//        // إظهار تفاصيل المستخدم الذي سيتم حذفه
//        [HttpPost]
//        public IActionResult Delete(int id)
//        {
//            var user = Table_Users.Find(id);
//            if (user != null)
//            {
//                Table_Users.Remove(user);
//                _context.SaveChanges();
//                return Ok(); // إرجاع حالة نجاح
//            }
//            return NotFound(); // إرجاع حالة "غير موجود" إذا لم يتم العثور على العميل
//        }


//        [HttpGet]
//        public IActionResult Details(int id)
//        {
//            User entity = Table_Users.FirstOrDefault(a => a.Id == id); // lambda
//            var model = new UserModel
//            {
//                Id = entity.Id,
//                Username = entity.Username,
//                Password = "", // يمكنك الاحتفاظ بكلمة المرور فارغة لأغراض الأمان
//                Email = entity.Email,
//                MobileNo = entity.MobileNo
//            };
//            // البحث عن المستخدم باستخدام id
//            if (model == null)
//            {
//                return NotFound(); 
//            }

//            return View(model); 
//        }
//    }
//}