namespace Calculator
{
    public partial class Form1 : Form
    {
        double currentValue = 0;
        string currentOp = "";
        bool newEntry = true;

        public Form1()
        {
            InitializeComponent();
        }
        private void Digit_Click(object sender, EventArgs e)
        {
               var b = (Button)sender;
            if (newEntry)
            {
                txtDisplay.Text = (b.Text == ".") ? "0." : b.Text;
                newEntry = false;
                return;
            }
            if (b.Text == "." && txtDisplay.Text.Contains(".")) return; //This ensures only one decimal point per number.
            txtDisplay.Text += b.Text;//If none of the above conditions matched, the digit/decimal is simply appended to the current display.

        }
        private void Operator_Click(object sender, EventArgs e)
        {

            var b = (Button)sender; // typecasts the sender to button
            if(double.TryParse(txtDisplay.Text, out var v))
            {                                               /* Tries to convert whatever is in txtDisplay.Text into a number (double). 
                                                             * If conversion succeeds, it stores that number into variable v. */
                if (!string.IsNullOrEmpty(currentOp))
                    currentValue = Compute(currentValue, v, currentOp);
                else
                    currentValue = v;
                txtDisplay.Text = currentValue.ToString();
            }
            currentOp = b.Text;
            newEntry = true;

        }
        private void Clear_Click(object sender, EventArgs e)
        {
            currentValue = 0; 
            currentOp = ""; 
            txtDisplay.Text = "0"; 
            newEntry = true;
        }
        private void Delete_Click(object sender, EventArgs e)
        {
            if(txtDisplay.Text.Length > 0)
            {
                txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1);
            }
        }
        private double Compute(double a, double b, string op) =>
        op switch
        {
            "+" => a + b,
            "-" => a - b,
            "×" or "*" => a * b,
            "÷" or "/" => b == 0 ? throw new DivideByZeroException() : a / b,
            _ => b
        };
        private void Equals_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtDisplay.Text, out var v)) /*Reads the current number on the screen (txtDisplay.Text).
                                                               * Converts it into a double (stored in v).*/
                return;
            try { currentValue = Compute(currentValue, v, currentOp); txtDisplay.Text = currentValue.ToString(); }
            catch (DivideByZeroException) { txtDisplay.Text = "Error"; }
            currentOp = ""; newEntry = true;
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // code here
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // code here
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            // Digits (0–9)
            if (e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9)
            {
                txtDisplay.Text += (e.KeyCode - Keys.D0).ToString();
            }
            else if (e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.NumPad9) // Numpad
            {
                txtDisplay.Text += (e.KeyCode - Keys.NumPad0).ToString();
            }
            // Operators
            else if (e.KeyCode == Keys.Add) txtDisplay.Text += "+";
            else if (e.KeyCode == Keys.Subtract) txtDisplay.Text += "-";
            else if (e.KeyCode == Keys.Multiply) txtDisplay.Text += "×";
            else if (e.KeyCode == Keys.Divide) txtDisplay.Text += "÷";

            // Enter = Equals
            else if (e.KeyCode == Keys.Enter)
            {
                Equals_Click(sender, e);
            }

            // Backspace = Delete
            else if (e.KeyCode == Keys.Back)
            {
                Delete_Click(sender, e);
            }
        }

    }
}
