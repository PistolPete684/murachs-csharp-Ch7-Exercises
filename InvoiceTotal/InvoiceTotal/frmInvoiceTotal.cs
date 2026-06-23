using System.Xml.Linq;

namespace InvoiceTotal
{
    public partial class frmInvoiceTotal : Form
    {
        public frmInvoiceTotal()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (isValid())
                {
                    decimal subtotal = Decimal.Parse(txtSubtotal.Text);
                    decimal discountPct = .25m;
                    decimal discountAmt = Math.Round(subtotal * discountPct, 2);
                    decimal invoiceTotal = Math.Round(subtotal - discountAmt, 2);

                    txtDiscountPct.Text = discountPct.ToString("p1");
                    txtDiscountAmt.Text = discountAmt.ToString("c");
                    txtTotal.Text = invoiceTotal.ToString("c"); 
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(
                    ex.Message + "\n\n" +
                    ex.GetType().ToString + "\n\n" +
                    ex.StackTrace, "Exception"
                    );
            }
        }

        private bool isValid()
        {
            bool validData = true;
            string errorMessage = "";

            errorMessage += IsPresent(txtSubtotal.Text, "Subtotal");
            errorMessage += IsDecimal(txtSubtotal.Text, "Subtotal");
            errorMessage += ValidRange(txtSubtotal.Text, "Subtotal");

            if (errorMessage != "")
            {
                validData = false;
                MessageBox.Show(errorMessage, "Entry Error");
            }

            return validData;
        }

        private string IsDecimal(string value, string name)
        {
            string msg = "";
            if (!Decimal.TryParse(value, out _))
            {
                msg = name + " must be a valid integer value.\n";
            }
            return msg;
        }

        private string IsPresent(string value, string name)
        {
            string msg = "";
            if (txtSubtotal.Text == "")
            {
                msg = name + " must be entered to continue.\n";
            }
            return msg;
        }

        private string ValidRange(string value, string name)
        {
            decimal subtotal = Convert.ToDecimal(txtSubtotal.Text);
            string msg = "";
            if (subtotal <= 0)
            {
                msg = name + " must be greater than 0.\n";
 

            } else if (subtotal >= 10000)
            {
                msg = name + " must be less than 10,000.\n";
            }
            return msg;
        }



        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}