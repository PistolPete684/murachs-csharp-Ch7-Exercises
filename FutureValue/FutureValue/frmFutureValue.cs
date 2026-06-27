namespace FutureValue
{
    public partial class frmFutureValue : Form
    {
        public frmFutureValue()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (IsValidData())
                {
                    decimal monthlyInvestment = Convert.ToDecimal(txtMonthlyInvestment.Text);
                    decimal yearlyInterestRate = Convert.ToDecimal(txtInterestRate.Text);
                    int years = Convert.ToInt32(txtYears.Text);

                    int months = years * 12;
                    decimal monthlyInterestRate = yearlyInterestRate / 12 / 100;

                    decimal futureValue = CalculateFutureValue(monthlyInvestment, months, monthlyInterestRate);

                    txtFutureValue.Text = futureValue.ToString("c");
                    txtMonthlyInvestment.Focus(); 
                }
            }
            //catch (FormatException)
            //{

            //    MessageBox.Show(
            //        "The format is whack yo'",
            //        "Check your formatting fool"
            //        );
            //}
            //catch (OverflowException)
            //{
            //    MessageBox.Show(
            //        "Oh my goodness, it's overflowing!!!",
            //        "Overflow Error"
            //        );
            //}
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message + "\n" +
                    ex.GetType().ToString() + "\n" +
                    ex.StackTrace, "Exception"
                    );
            }
        }

        private static decimal CalculateFutureValue(decimal monthlyInvestment, int months, decimal monthlyInterestRate)
        {
            decimal futureValue = 0m;
            for (int i = 0; i < months; i++)
            {
                futureValue = (futureValue + monthlyInvestment)
                            * (1 + monthlyInterestRate);
            }

            //throw new Exception("Danger Will Robinson: Unknown error");

            return futureValue;
        }

        private bool IsValidData()
        {
            bool isValid = true;
            string errorMessage = "";

            // txtMonthlyInvestment
            errorMessage += IsDecimal(txtMonthlyInvestment.Text, "Monthly Investment");
            errorMessage += IsWithinRange(txtMonthlyInvestment.Text, "Monthly Investment", 1, 1000);

            // txtInterstRate
            errorMessage += IsDecimal(txtInterestRate.Text, "Interest Rate");
            errorMessage += IsWithinRange(txtInterestRate.Text, "Interest Rate", 0, 10);

            // txtYears
            errorMessage += IsInt32(txtYears.Text, "Years");
            errorMessage += IsWithinRange(txtYears.Text, "Years", 1, 100);

            if(errorMessage != "")
            {
                isValid = false;
                MessageBox.Show(errorMessage, "Entry Error");
            }

            return isValid;
        }

        private string IsDecimal(string value, string name)
        {
            string msg = "";
            if (!Decimal.TryParse(value, out _))
            {
                msg = name + " must be a valid decimal value.\n";
            }
            return msg;
        }

        private string IsInt32(string value, string name)
        {
            string msg = "";
            if (!Int32.TryParse(value, out _))
            {
                msg = name + " must be a whole number\n";
            }

            return msg;
        }

        private string IsWithinRange(string value, string name, decimal min, decimal max)
        {
            string msg = "";
            if (Decimal.TryParse(value, out decimal number))
            {
                if (number < min || number > max)
                {
                    msg = name + " must be between " + min + " and " + max + ".\n";
                }
            }

            return msg;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearFutureValue(object sender, EventArgs e)
        {
            txtFutureValue.Text = "";
        }



    }
}