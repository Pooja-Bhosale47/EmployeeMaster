using EmployeeMaster.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EmployeeMaster.Controllers
{
    public class EmployeeController : Controller
    {
        // GET: Employee

        string cs =
            ConfigurationManager.ConnectionStrings["constr"].ConnectionString;

        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Save(EmployeeModel model)
        {
            string Path = "";

            if(model.Image!=null)
            {
                Path = "/Uploads/" + model.Image.FileName;

                model.Image.SaveAs(Server.MapPath(Path));
            }

            SqlConnection con = new SqlConnection(cs);

            SqlCommand cmd = new SqlCommand("SaveEmployee", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@FirstName",model.FirstName);
            cmd.Parameters.AddWithValue("@LastName", model.LastName);
            cmd.Parameters.AddWithValue("@Gender", model.Gender);
            cmd.Parameters.AddWithValue("@DOB", model.DOB);
            cmd.Parameters.AddWithValue("@ImagePath", Path);
            cmd.Parameters.AddWithValue("@Address", model.Address);

            con.Open();

            int empId =
                Convert.ToInt32(cmd.ExecuteScalar());

            foreach (var item in model.SalaryList)
            {
                SqlCommand cmd2 =
                    new SqlCommand("SaveSalaryDetails", con);

                cmd2.CommandType =
                    CommandType.StoredProcedure;

                cmd2.Parameters.AddWithValue("@EmpId", empId);
                cmd2.Parameters.AddWithValue("@FromDate", item.FromDate);
                cmd2.Parameters.AddWithValue("@ToDate", item.ToDate);
                cmd2.Parameters.AddWithValue("@Basic", item.Basic);
                cmd2.Parameters.AddWithValue("@HRA", item.HRA);
                cmd2.Parameters.AddWithValue("@Travel", item.Travel);

                cmd2.ExecuteNonQuery();
            }

            con.Close();

            return RedirectToAction("Index");
        }
    }
}