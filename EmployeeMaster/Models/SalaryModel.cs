using System;
using System.Collections.Generic;
using System.EnterpriseServices.Internal;
using System.Linq;
using System.Web;

namespace EmployeeMaster.Models
{
    public class SalaryModel
    {
        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }

        public decimal Basic {  get; set; }

        public decimal HRA { get; set; }

        public decimal Travel { get; set; }

    }
}