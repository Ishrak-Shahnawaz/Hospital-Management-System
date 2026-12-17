using HospitalManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace HospitalManagement.Controllers
{
    public class ManageAdminController : Controller
    {
        private readonly HospitalDbContext db = new HospitalDbContext();

        // ---------------------------------------------
        // 1. Main Dashboard
        // ---------------------------------------------
        [HttpGet]
        public ActionResult AdminBackground()
        {
            ViewBag.ActiveTab = Session["ActiveTab"] as string ?? "doctors";
            return View();
        }

        // Returns only the doctors <tbody> HTML (with pagination)
        [HttpGet]
        public ActionResult _DoctorsTable(int docPage = 1, string search = "", string status = "active")
        {
            const int pageSize = 7;
            var query = db.Doctors.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(d => d.doctor_name.Contains(search)
                                      || d.doctor_specialty.Contains(search)
                                      || d.doctor_email.Contains(search));

            if (status != "All")
                query = query.Where(d => d.doctor_status == status);

            var ordered = query.OrderByDescending(d => d.doctor_id);
            int total = ordered.Count();
            int totalPages = (int)Math.Ceiling(total / (double)pageSize);

            if (docPage < 1) docPage = 1;
            if (docPage > totalPages && totalPages > 0) docPage = totalPages;

            ViewBag.Doctors = ordered.Skip((docPage - 1) * pageSize).Take(pageSize).ToList();
            ViewBag.DocPage = docPage;
            ViewBag.TotalDocPages = totalPages;

            return PartialView("~/Views/ManageAdmin/_DoctorsTable.cshtml");
        }

        // Returns only the patients <tbody> HTML
        [HttpGet]
        public ActionResult _PatientsTable(int patPage = 1, string search = "", string status = "active")
        {
            const int pageSize = 7;
            var query = db.Patients.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p => p.patient_name.Contains(search)
                                      || p.patient_email.Contains(search)
                                      || (p.patient_phone_number != null && p.patient_phone_number.Contains(search)));
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(p => p.patient_status == status);
            }

            var ordered = query.OrderByDescending(p => p.patient_id);
            int total = ordered.Count();
            int totalPages = (int)Math.Ceiling(total / (double)pageSize);

            if (patPage < 1) patPage = 1;
            if (patPage > totalPages && totalPages > 0) patPage = totalPages;

            ViewBag.Patients = ordered.Skip((patPage - 1) * pageSize).Take(pageSize).ToList();
            ViewBag.PatPage = patPage;
            ViewBag.TotalPatPages = totalPages;

            return PartialView("~/Views/ManageAdmin/_PatientsTable.cshtml");
        }

        // ---------------------------------------------
        // 2. Patient Actions
        // ---------------------------------------------
        public ActionResult AddPatient()
        {
            return PartialView("~/Views/ManageAdmin/AddPatient.cshtml");
        }

        public ActionResult TogglePatientStatus(int id)
        {
            var patient = db.Patients.Find(id);
            if (patient != null)
            {
                patient.patient_status = patient.patient_status == "active" ? "disabled" : "active";
                db.SaveChanges();
            }
            return new HttpStatusCodeResult(200);
        }

        public ActionResult DeletePatient(int id)
        {
            var patient = db.Patients.Find(id);
            if (patient != null)
            {
                db.Patients.Remove(patient);
                db.SaveChanges();
            }
            Session["ActiveTab"] = "patients";
            return RedirectToAction("AdminBackground");
        }

        [HttpGet]
        public ActionResult PatientProfile(int id)
        {
            var patient = db.Patients.Find(id);
            if (patient == null) return HttpNotFound();
            return PartialView("~/Views/ManageAdmin/PatientProfile.cshtml", patient);
        }

        [HttpPost]
        public ActionResult SavePatientProfile(
            int patient_id,
            string patient_name,
            string patient_gender,
            DateTime? patient_dob,
            string patient_address,
            string patient_email,
            string patient_phone_number,
            string patient_status,
            string new_password,
            string confirm_password)
        {
            var patient = db.Patients.Find(patient_id);
            if (patient == null) return HttpNotFound();

            patient.patient_name = patient_name;
            patient.patient_gender = patient_gender;
            patient.patient_dob = patient_dob;
            patient.patient_address = patient_address;
            patient.patient_email = patient_email;
            patient.patient_phone_number = patient_phone_number;
            patient.patient_status = patient_status;

            // Only update password if Admin typed a new one
            if (!string.IsNullOrWhiteSpace(new_password))
            {
                if (new_password != confirm_password)
                {
                    TempData["Error"] = "Passwords do not match.";
                    return RedirectToAction("AdminBackground", new { tab = "patients" });
                }
                patient.patient_password_hash = new_password;
            }

            db.SaveChanges();

            Session["ActiveTab"] = "patients";
            return RedirectToAction("AdminBackground");
        }

        // ---------------------------------------------
        // 3. Doctor Actions
        // ---------------------------------------------
        public ActionResult AddDoctor()
        {
            return PartialView("~/Views/ManageAdmin/AddDoctor.cshtml");
        }

        public ActionResult ToggleDoctorStatus(int id)
        {
            var doc = db.Doctors.Find(id);
            if (doc != null)
            {
                doc.doctor_status = doc.doctor_status == "active" ? "disabled" : "active";
                db.SaveChanges();
            }
            return new HttpStatusCodeResult(200);
        }

        public ActionResult DeleteDoctor(int id)
        {
            var doc = db.Doctors.Find(id);
            if (doc != null)
            {
                db.Doctors.Remove(doc);
                db.SaveChanges();
            }
            Session["ActiveTab"] = "doctors";
            return RedirectToAction("AdminBackground");
        }

        [HttpGet]
        public ActionResult DoctorProfile(int id)
        {
            var doctor = db.Doctors.Find(id);
            if (doctor == null) return HttpNotFound();
            return PartialView("~/Views/ManageAdmin/DoctorProfile.cshtml", doctor);
        }

        [HttpPost]
        public ActionResult SaveDoctorProfile(
            int doctor_id,
            string doctor_name,
            string doctor_specialty,
            string doctor_qualification,
            string doctor_gender,
            DateTime? doctor_dob,
            string doctor_address,
            string doctor_email,
            string doctor_phone_number,
            string doctor_status,
            string new_password,
            string confirm_password)
        {
            var doctor = db.Doctors.Find(doctor_id);
            if (doctor == null) return HttpNotFound();

            doctor.doctor_name = doctor_name;
            doctor.doctor_specialty = doctor_specialty;
            doctor.doctor_qualification = doctor_qualification;
            doctor.doctor_gender = doctor_gender;
            doctor.doctor_dob = doctor_dob;
            doctor.doctor_address = doctor_address;
            doctor.doctor_email = doctor_email;
            doctor.doctor_phone_number = doctor_phone_number;
            doctor.doctor_status = doctor_status;

            if (!string.IsNullOrWhiteSpace(new_password))
            {
                if (new_password != confirm_password)
                {
                    TempData["Error"] = "Passwords do not match.";
                    return RedirectToAction("AdminBackground", new { tab = "doctors" });
                }
                doctor.doctor_password_hash = new_password;
            }

            db.SaveChanges();

            Session["ActiveTab"] = "doctors";
            return RedirectToAction("AdminBackground");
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

        

        

    }
}