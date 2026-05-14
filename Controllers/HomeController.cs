using IDGS904ASP.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace IDGS904ASP.Controllers
{
    public class HomeController : Controller
    {
        //public ActionResult Index()
        //{
        //    return View();
        //}

        //public ViewResult Index() {

        //    return View();
        //
        //    
        //}

        // Formato para devolver solo texto
        //  public ContentResult Index()
        //{
        //    return Content("J balvin xd . Net");
        //}



        // Formato para devolver un Json

        //public ActionResult index() {
        //    var alumno1 = new Persona(){nombre = "Marcos",Edad = 15,Empleado = true,};
        //    // Metodos 
        //    var alumno2 = new Persona() { nombre = "Mario", Edad = 17, Empleado = false, };
        //    return Json(new List<Persona>() { alumno1, alumno2 }, JsonRequestBehavior.AllowGet);
        //}


        // Redireccionar a otra pagina 
        //public RedirectResult Index() {


        //    return Redirect("https://www.google.com");
        //}


        //  Redigire una funcion de mi otro controlador 
        //public RedirectToRouteResult index() {
        //    return RedirectToAction("index","Prueba");
        //}


        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        
    }
}