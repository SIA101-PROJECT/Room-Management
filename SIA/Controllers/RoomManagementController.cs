using SIA.AppDBContexts;
using SIA.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SIA.Controllers
{
    public class RoomManagementController : Controller
    {
        private readonly MongoDBContexts _contexts = new MongoDBContexts();
        // GET: RoomManagement

        [HttpPost]
        public JsonResult Create (RoomManagement roomManagement)
        {
            _contexts.RoomManagement.InsertOne(roomManagement);
            return Json(new {success = true, message = "Room created successfully"});
        }

        [HttpGet]
        public ContentResult Sample() 
        {
            return Content("dTitei");
        } 
    }
}