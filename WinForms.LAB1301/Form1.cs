namespace WinForms.LAB1301
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            Employee emp;

            if (rdoFullTime.Checked)
            {
                emp = new FullTimeEmployee()
                {
                    Name = txtName.Text,
                    MonthlySalary = double.Parse(txtSalary.Text)
                };
            }
            else
            {
                emp = new PartTimeEmployee()
                {
                    Name = txtName.Text,
                    Hours = int.Parse(txtHour.Text),
                    Rate = double.Parse(txtRate.Text)
                };
            }

            double salary = emp.CalculateSalary(); // Polymorphism
            lblResult.Text = "เงินเดือน = " + salary.ToString("N2");
            emp.ShowInfo();
        }
    }
}
