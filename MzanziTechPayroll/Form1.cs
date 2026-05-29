

namespace MzanziTechPayroll
{
    public partial class frmPayroll : Form
    {
        public frmPayroll()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            const decimal HOURLY_RATE = 950.00m;
            const decimal UIF_RATE = 0.01m;
            const decimal MEMBERSHIP_RATE = 0.13M;

            string contractorName;
            decimal hoursWorked;
            int dependants;

            decimal grossPay;
            decimal uifDeduction;
            decimal payeDeduction;
            decimal membershipFee;
            decimal totalDeductions;
            decimal netPay;

            if (txtName.Text == "")
            {
                MessageBox.Show("Please enter a contractor name");
                txtName.Focus();
                return;
            }

            if (!decimal.TryParse(txtHours.Text, out hoursWorked))
            {
                MessageBox.Show("Please enter valid hours worked");
                txtHours.Focus();
                return;
            }

            if (!int.TryParse(txtDependants.Text, out dependants))
            {
                MessageBox.Show("Please enter valid number of dependants");
                txtDependants.Focus();
                return;
            }

            if (hoursWorked < 0 || dependants < 0)
            {
                MessageBox.Show("Values cannot be negative");
                return;
            }

            contractorName = txtName.Text;

            PayrollCalculator payroll = new PayrollCalculator();

            grossPay = payroll.CalculateGrossPay(hoursWorked);

            uifDeduction = payroll.CalculateUIF(grossPay);

            payeDeduction = payroll.CalculatePAYE(grossPay, dependants);

            membershipFee = payroll.CalculateMembership(grossPay);

            totalDeductions =
                uifDeduction + payeDeduction + membershipFee;

            netPay = payroll.CalculateNetPay(
                grossPay,
                uifDeduction,
                payeDeduction,
                membershipFee);

            txtGross.Text = grossPay.ToString("C",
                System.Globalization.CultureInfo.CreateSpecificCulture("en-ZA"));
            txtUif.Text = uifDeduction.ToString("C",
                System.Globalization.CultureInfo.CreateSpecificCulture("en-ZA"));
            txtPAYE.Text = payeDeduction.ToString("C",
                System.Globalization.CultureInfo.CreateSpecificCulture("en-ZA"));
            txtMembership.Text = membershipFee.ToString("C",
                System.Globalization.CultureInfo.CreateSpecificCulture("en-ZA"));
            txtTotalDeduction.Text = totalDeductions.ToString("C",
                System.Globalization.CultureInfo.CreateSpecificCulture("en-ZA"));
            txtNet.Text = netPay.ToString("C",
                System.Globalization.CultureInfo.CreateSpecificCulture("en-ZA"));
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtHours.Clear();
            txtDependants.Clear();

            txtGross.Clear();
            txtPAYE.Clear();
            txtUif.Clear();
            txtMembership.Clear();
            txtTotalDeduction.Clear();
            txtNet.Clear();

            txtName.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
