using DAL;
using DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using MyFirstAPP.DAL.Services;
using MyFirstAPP.Models;
using System;
using System.Linq;

namespace MyFirstAPP.Controllers
{
    
    public class CustomerController : Controller
    {
        private readonly ICustomerService _service;

        public CustomerController(ICustomerService customerService)
        {
            _service = customerService;
        }
        public IActionResult Index()
        {

            return View();
        }
       
        [HttpGet]
        public IActionResult Create()
        {
            var model = new CustomerModel();
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(CustomerModel model)
        {
            if (ModelState.IsValid)
            {
                var entity = new Customer
                {
                    CustomerName = model.CustomerName,
                    Phone = model.Phone
                };
                bool result = _service.Create(entity);
                if (!result)
                {
                    return View(model);
                }
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Edit(int? id)
        {
            var entity = _service.GetById(id);
            if (entity == null)
            {
                return NotFound();
            }

            var model = new CustomerModel
            {
                Id = entity.Id,
                CustomerName = entity.CustomerName,
                Phone = entity.Phone
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(CustomerModel model)
        {
            var entity = _service.GetById(model.Id);
            if (entity == null)
            {
                return BadRequest(ModelState);
            }

            entity.CustomerName = model.CustomerName;
            entity.Phone = model.Phone;
            var result = _service.Update(entity);
            if (!result)
            {
                return View(model);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int? id)
        {
            var result = _service.Delete(id);
            if (!result)
            {
                return NotFound();
            }
            return Ok();
        }

        [HttpGet] 
        public IActionResult Details(int? id)

        {
            if (id == null)
            {
                return RedirectToAction("Index"); // إعادة توجيه إلى القائمة إذا كان ID غير موجود
            }
            var entity = _service.GetById(id);
            if (entity == null)
            {

                TempData["ErrorMessage"] = id + " ID غير موجود"; // حفظ الرسالة في TempData
                return RedirectToAction("Index"); // إعادة توجيه إلى قائمة العملاء
            }

            var model = new CustomerModel
            {
                Id = entity.Id,
                CustomerName = entity.CustomerName,
                Phone = entity.Phone
            };
            return View(model);
        }


        // دالة  لتحميل بيانات العملاء (AJAX)
        [HttpGet]
        public IActionResult GetData(int? page = 1, int? pageSize = 20, int? customerId = null)
        {
            if (page == null || pageSize == null)
            {
                return BadRequest();
            }

            var customersQuery = _service.GetAll();

            if (customerId.HasValue)
            {
                customersQuery = customersQuery.Where(c => c.Id == customerId.Value);
            }

            var customers = customersQuery
                .Skip((page.Value - 1) * pageSize.Value)
                .Take(pageSize.Value)
                .ToList();

            int totalRecords = customersQuery.Count();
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