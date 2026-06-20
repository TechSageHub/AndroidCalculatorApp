namespace SimpleCalculator;

public partial class MainPage : ContentPage
{
    private string currentInput = "";
    private double? firstNumber = null;
    private string? currentOperator = null;
    private bool isNewEntry = true;

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnNumberClicked(object? sender, EventArgs e)
    {
        if (sender is Button button)
        {
            if (isNewEntry)
            {
                currentInput = "";
                isNewEntry = false;
            }
            currentInput += button.Text;
            UpdateDisplay();
        }
    }

    private void OnDecimalClicked(object? sender, EventArgs e)
    {
        if (isNewEntry)
        {
            currentInput = "0.";
            isNewEntry = false;
            UpdateDisplay();
            return;
        }
        if (!currentInput.Contains("."))
        {
            currentInput += ".";
            UpdateDisplay();
        }
    }

    private void OnOperatorClicked(object? sender, EventArgs e)
    {
        if (sender is Button button)
        {
            if (firstNumber.HasValue && !isNewEntry)
            {
                Calculate();
            }
            firstNumber = GetCurrentNumber();
            currentOperator = button.Text;
            isNewEntry = true;
            UpdateExpression();
        }
    }

    private void OnEqualsClicked(object? sender, EventArgs e)
    {
        if (firstNumber.HasValue && currentOperator != null)
        {
            Calculate();
            firstNumber = null;
            currentOperator = null;
            ExpressionLabel.Text = "";
        }
    }

    private void OnClearClicked(object? sender, EventArgs e)
    {
        currentInput = "";
        firstNumber = null;
        currentOperator = null;
        isNewEntry = true;
        ResultLabel.Text = "0";
        ExpressionLabel.Text = "";
    }

    private void OnNegateClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(currentInput) || currentInput == "0")
            return;
        if (currentInput.StartsWith("-"))
            currentInput = currentInput.TrimStart('-');
        else
            currentInput = "-" + currentInput;
        UpdateDisplay();
    }

    private void OnPercentClicked(object? sender, EventArgs e)
    {
        var num = GetCurrentNumber();
        num /= 100.0;
        currentInput = num.ToString("G");
        isNewEntry = true;
        UpdateDisplay();
    }

    private double GetCurrentNumber()
    {
        if (string.IsNullOrEmpty(currentInput))
            return 0;
        if (currentInput == "-")
            return 0;
        return double.Parse(currentInput, System.Globalization.CultureInfo.InvariantCulture);
    }

    private void UpdateDisplay()
    {
        if (string.IsNullOrEmpty(currentInput))
            ResultLabel.Text = "0";
        else
            ResultLabel.Text = currentInput;
    }

    private void UpdateExpression()
    {
        if (firstNumber.HasValue && currentOperator != null)
        {
            var opSymbol = currentOperator switch
            {
                "÷" => "÷",
                "×" => "×",
                "−" => "−",
                "+" => "+",
                _ => currentOperator
            };
            ExpressionLabel.Text = $"{firstNumber.Value:G} {opSymbol}";
        }
    }

    private void Calculate()
    {
        var secondNumber = GetCurrentNumber();
        double result = currentOperator switch
        {
            "+" => firstNumber!.Value + secondNumber,
            "−" => firstNumber!.Value - secondNumber,
            "×" => firstNumber!.Value * secondNumber,
            "÷" => secondNumber != 0 ? firstNumber!.Value / secondNumber : double.NaN,
            _ => secondNumber
        };

        if (double.IsNaN(result))
        {
            ResultLabel.Text = "Error";
            currentInput = "";
            firstNumber = null;
            currentOperator = null;
            isNewEntry = true;
            return;
        }

        if (double.IsInfinity(result))
        {
            ResultLabel.Text = "Error";
            currentInput = "";
            firstNumber = null;
            currentOperator = null;
            isNewEntry = true;
            return;
        }

        currentInput = result.ToString("G");
        ResultLabel.Text = currentInput;
        firstNumber = result;
        isNewEntry = true;
    }
}
