using SIA.AppDBContexts;
using SIA.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SIA.Controllers
{
    public class TestController : Controller
    {
        private readonly MongoDBContexts _context = new MongoDBContexts();
        // GET: Test

        [HttpPost]
        public JsonResult Create(Test test)
        {
            _context.Test.InsertOne(test);
            return Json(new { success = true, message = "Employee created successfully." });
        }
    }
}