using System;
using System.Collections.Generic;
using System.Text;

namespace WinForms.LAB1301
{

    class FullTimeEmployee : Employee
    {
        private double monthlySalary;

        public double MonthlySalary
        {
            get { return monthlySalary; }
            set
            {
                if (value > 0)
                    monthlySalary = value;
            }
        }

        public override double CalculateSalary()
        {
            return MonthlySalary;
        }
    }
}
