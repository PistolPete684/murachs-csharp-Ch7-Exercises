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
                decimal subtotal = Decimal.Parse(txtSubtotal.Text);
                decimal discountPct = .25m;
                decimal discountAmt = Math.Round(subtotal * discountPct, 2);
                decimal invoiceTotal = Math.Round(subtotal - discountAmt, 2);

                txtDiscountPct.Text = discountPct.ToString("p1");
                txtDiscountAmt.Text = discountAmt.ToString("c");
                txtTotal.Text = invoiceTotal.ToString("c");
            }
            catch (Exception ex)
            {

                MessageBox.Show(
                    ex.Message + "Please enter a valid decimal",
                    ex.GetType().ToString() + "Error"
                    );
            }

            txtSubtotal.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}