using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace HospitalManagement.Controllers
{
    public class ManageAdminController : Controller
    {
        // GET: ManageAdmin

        public ActionResult AddDoctor()
        {
            return PartialView("~/Views/ManageAdmin/AddDoctor.cshtml");
        }

        public ActionResult AddPatient()
        {
            return PartialView("~/Views/ManageAdmin/AddPatient.cshtml");
        }

        public ActionResult AddBranch()
        {
            return PartialView("~/Views/ManageAdmin/AddBranch.cshtml");
        }

        public ActionResult BlockDay()
        {
            return View();
        }

        public ActionResult ViewConsult()
        {
            return View();
        }

        public ActionResult WalkinPatient()
        {
            return View();
        }

        public ActionResult PatientHistory()
        {
            return View();
        }

        public ActionResult NewPatient()
        {
            return View();
        }

        public ActionResult BranchSchedule()
        {
            return View();
        }

        public ActionResult PatientProfile()
        {
            return View();
        }

        public ActionResult DoctorSchedule()
        {
            return View();
        }

        public ActionResult BlockSlot()
        {
            return View();
        }

        public ActionResult CancelSlot()
        {
            return View();
        }

        public ActionResult AdminBackground()
        {
            return View();
        }

    }
}