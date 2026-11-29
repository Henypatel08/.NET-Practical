
using System.Web.Mvc;
using P_11.DAL;
using P_11.Models;

namespace P_11.Controllers
{
    public class ServiceRequestController : Controller
    {
        private ServiceRequestDAL dal = new ServiceRequestDAL();

        public ActionResult Index()
        {
            return View(dal.GetAll());
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ServiceRequest request)
        {
            if (ModelState.IsValid)
            {
                dal.Insert(request);
                return RedirectToAction("Index");
            }

            return View(request);
        }

        public ActionResult UpdateStatus(int id)
        {
            ViewBag.RequestId = id;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateStatus(int id, string status)
        {
            dal.UpdateStatus(id, status);
            return RedirectToAction("Index");
        }
    }
}
