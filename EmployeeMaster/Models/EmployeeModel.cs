using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;



namespace EmployeeMaster.Models
{
    public class EmployeeModel
    {
        public int EmpId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }
        
        public string Gender { get; set; }

        public DateTime? DOB { get; set; }

        public HttpPostedFileBase Image {  get; set; }

        public string Address { get; set; }

        public List<SalaryModel> SalaryList { get; set; }
    }
}