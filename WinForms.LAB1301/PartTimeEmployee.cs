using System;
using System.Collections.Generic;
using System.Text;

namespace WinForms.LAB1301
{
    class PartTimeEmployee : Employee
    {
        public int Hours { get; set; }
        public double Rate { get; set; }

        public override double CalculateSalary()
        {
            return Hours * Rate;
        }
    }
}
