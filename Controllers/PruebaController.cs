using IDGS904ASP.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace IDGS904ASP.Controllers
{
    public class PruebaController : Controller
    {
        // GET: Prueba
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Contacto()
        {

            // Toma se declaran y se mandan a la vista
            ViewBag.Nombre = "Axel Martinez dupuy";
            ViewBag.Titulo = "MISEC";
            ViewBag["Materia"] = "DWI";
            return View();
        }

        public ActionResult Empleado()
        {
            var persona = new Persona() {
                nombre = "Carlos pepe",
                Edad = 14,
                Empleado = true,
                Nacimiento = new DateTime(2000,1, 1)

            };
            ViewBag.Propiedad = persona;
            return View();
            
        }
        public ActionResult Listas()
        {
            return View();
        }
        
    }
}