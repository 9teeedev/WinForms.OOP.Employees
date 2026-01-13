using System;
using System.Collections.Generic;
using System.Text;

namespace WinForms.LAB1301
{
    abstract class Employee
    {
        public string Name { get; set; }

        public abstract double CalculateSalary();

        public void ShowInfo()
        {
            MessageBox.Show("ชื่อพนักงาน: " + Name, "Show Name", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        }
    }
}
