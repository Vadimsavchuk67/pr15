namespace PR15_KeyboardEventsCalculator;

public partial class Form1 : Form
{
    private double firstNumber;
    private string operation = "";
    private bool isOperationSelected;

    public Form1()
    {
        InitializeComponent();
    }

    private void NumberButton_Click(object sender, EventArgs e)
    {
        string buttonText = ((Button)sender).Text;
        AddDigitToDisplay(buttonText);
    }

    private void Form1_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9)
        {
            string digit = (e.KeyCode - Keys.D0).ToString();
            AddDigitToDisplay(digit);
            e.Handled = true;
            return;
        }

        if (e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.NumPad9)
        {
            string digit = (e.KeyCode - Keys.NumPad0).ToString();
            AddDigitToDisplay(digit);
            e.Handled = true;
        }
    }

    private void AddDigitToDisplay(string digit)
    {
        if (isOperationSelected || lblDisplay.Text == "0" || lblDisplay.Text == "Помилка")
        {
            lblDisplay.Text = "";
            isOperationSelected = false;
        }

        if (digit == "." && lblDisplay.Text.Contains('.'))
        {
            return;
        }

        if (digit == "." && lblDisplay.Text == "")
        {
            lblDisplay.Text = "0";
        }

        lblDisplay.Text += digit;
    }

    private void btnPlus_Click(object sender, EventArgs e)
    {
        SelectOperation("+");
    }

    private void btnMinus_Click(object sender, EventArgs e)
    {
        SelectOperation("-");
    }

    private void btnMultiply_Click(object sender, EventArgs e)
    {
        SelectOperation("*");
    }

    private void btnDivide_Click(object sender, EventArgs e)
    {
        SelectOperation("/");
    }

    private void SelectOperation(string selectedOperation)
    {
        firstNumber = GetDisplayNumber();
        operation = selectedOperation;
        isOperationSelected = true;
    }

    private void btnEquals_Click(object sender, EventArgs e)
    {
        double secondNumber = GetDisplayNumber();
        double result;

        switch (operation)
        {
            case "+":
                result = firstNumber + secondNumber;
                break;
            case "-":
                result = firstNumber - secondNumber;
                break;
            case "*":
                result = firstNumber * secondNumber;
                break;
            case "/":
                if (secondNumber == 0)
                {
                    lblDisplay.Text = "Помилка";
                    operation = "";
                    isOperationSelected = true;
                    return;
                }

                result = firstNumber / secondNumber;
                break;
            default:
                return;
        }

        lblDisplay.Text = FormatNumber(result);
        operation = "";
        isOperationSelected = true;
    }

    private void btnClearEntry_Click(object sender, EventArgs e)
    {
        firstNumber = 0;
        operation = "";
        isOperationSelected = false;
        lblDisplay.Text = "0";
    }

    private void btnBackspace_Click(object sender, EventArgs e)
    {
        if (isOperationSelected || lblDisplay.Text.Length <= 1 || lblDisplay.Text == "Помилка")
        {
            lblDisplay.Text = "0";
            return;
        }

        lblDisplay.Text = lblDisplay.Text[..^1];
    }

    private void btnPercent_Click(object sender, EventArgs e)
    {
        double value = GetDisplayNumber();
        lblDisplay.Text = FormatNumber(value / 100);
        isOperationSelected = true;
    }

    private double GetDisplayNumber()
    {
        if (double.TryParse(lblDisplay.Text, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out double number))
        {
            return number;
        }

        return 0;
    }

    private static string FormatNumber(double number)
    {
        return number.ToString("0.##########", System.Globalization.CultureInfo.InvariantCulture);
    }
}
