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
            EmployeeModel model =
        new EmployeeModel();

            model.SalaryList =
                new List<SalaryModel>();

            model.SalaryList.Add(new SalaryModel());

            return View(model);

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
            cmd.Parameters.AddWithValue("@EmpId",model.EmpId);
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

            return RedirectToAction("List");
        }



        public ActionResult Edit(int id)
        {
            EmployeeModel model =
                new EmployeeModel();

            model.SalaryList =
                new List<SalaryModel>();

            SqlConnection con =
                new SqlConnection(cs);

            con.Open();

            SqlCommand cmd =
                new SqlCommand(
                    "SELECT * FROM Employee WHERE EmpId=@id",
                    con);
            cmd.Parameters.AddWithValue("@id", id);

            SqlDataReader dr =
                cmd.ExecuteReader();

            if (dr.Read())
            {
                model.EmpId =
                    Convert.ToInt32(dr["EmpId"]);

                model.FirstName =
                    dr["FirstName"].ToString();

                model.LastName =
                    dr["LastName"].ToString();

                model.Gender =
                    dr["Gender"].ToString();

                model.DOB =
                    Convert.ToDateTime(dr["DOB"]);

                model.Address =
                    dr["Address"].ToString();
            }
            dr.Close();

            SqlCommand cmd2 =
                new SqlCommand(
                    "SELECT * FROM SalaryDetails WHERE EmpId=@id",
                    con);

            cmd2.Parameters.AddWithValue("@id", id);

            SqlDataReader dr2 =
                cmd2.ExecuteReader();

            while (dr2.Read())
            {
                model.SalaryList.Add(
                    new SalaryModel
                    {
                        FromDate =
                            Convert.ToDateTime(dr2["FromDate"]),

                        ToDate =
                            Convert.ToDateTime(dr2["ToDate"]),

                        Basic =
                            Convert.ToDecimal(dr2["Basic"]),
                        HRA =
                    Convert.ToDecimal(dr2["HRA"]),

                        Travel =
                    Convert.ToDecimal(dr2["Travel"])
                    });
            }

            con.Close();

            return View("Index", model);
        }


        public ActionResult List()
        {
            List<EmployeeModel> list =
                new List<EmployeeModel>();

            SqlConnection con =
                new SqlConnection(cs);

            SqlCommand cmd =
                new SqlCommand(
                    "SELECT * FROM Employee",
                    con);

            con.Open();

            SqlDataReader dr =
                cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new EmployeeModel
                {
                    EmpId =
                        Convert.ToInt32(dr["EmpId"]),

                    FirstName =
                        dr["FirstName"].ToString(),

                    LastName =
                        dr["LastName"].ToString(),

                    Gender =
                        dr["Gender"].ToString()
                });
            }

            con.Close();

            return View(list);
        }
    }
}