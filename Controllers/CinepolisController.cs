using Antlr.Runtime.Misc;
using IDGS904ASP.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Diagnostics;


namespace IDGS904ASP.Controllers
{
    public class CinepolisController : Controller
    {
        //GET: Cinepolis

        [HttpGet]
       public ActionResult Cinepolis()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Cinepolis(Cinepolis op, string accion)
        {
            if (accion == "salir")
            {
               
                Process.GetCurrentProcess().Kill();

              
                return View();
            }

            op.Cinepolis2();
            return View(op);
        }
    }
}