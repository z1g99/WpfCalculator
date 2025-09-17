using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace WpfCalculator;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private static readonly string Separator = CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator;
    
    // Numbers
    private Number _currentNumber = new();
    private decimal _operand;
    private decimal _result;
    private decimal _memory;
    
    // States
    private Operation _currentOperation = Operation.None;
    private bool _isCalculationInProgress;
    private bool _repeatOperations;
    
    public MainWindow()
    {
        InitializeComponent();
        PointBtn.Content = Separator;
        UpdateDisplay(0);
    }

    private void UpdateDisplay(decimal number)
    {
        Display.Text = number.ToString("g29");
    }

    private void ExceptionsWrapper(Action action)
    {
        try
        {
            action();
        }
        catch (OverflowException)
        {
            Display.Text = "Переполнение";
            _currentNumber.Clear();
            _isCalculationInProgress = false;
        }
        catch (DivideByZeroException)
        {
            Display.Text = "Деление на ноль невозможно";
            _currentNumber.Clear();
            _isCalculationInProgress = false;
        }
    }

    private void DoCalculation()
    {
        if (!_isCalculationInProgress && !_repeatOperations)
        {
            _result = _currentNumber.Value;
        }
        else
        {
            if (!_repeatOperations)
            {
                _operand = _currentNumber.Value;
            }
            switch (_currentOperation)
            {
                case Operation.None:
                    break;
                case Operation.Addition:
                    _result += _operand;
                    break;
                case Operation.Subtraction:
                    _result -= _operand;
                    break;
                case Operation.Multiplication:
                    _result *= _operand;
                    break;
                case Operation.Division:
                    _result /= _operand;
                    break;
                case Operation.Exponentiation:
                    _result = (decimal)Math.Pow((double)_result, (double)_operand);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        _isCalculationInProgress = true;
    }

    private void DoOperation(Operation operation)
    {
        ExceptionsWrapper(() =>
        {
            _repeatOperations = false;
            DoCalculation();
            _currentOperation = operation;
            UpdateDisplay(_result);
            _currentNumber.Clear();
        });
    }
    
    // Input
    
    private void NumberInputBtn_OnClick(object sender, RoutedEventArgs e)
    {
        var clickedButton = sender as Button;

        ExceptionsWrapper(() =>
        {
            if (!_currentNumber.FractionalPart)
            {
                _currentNumber.Value = _currentNumber.Value * 10.0m + Convert.ToDecimal(clickedButton?.Tag);
            }
            else
            {
                _currentNumber.Scale++;
                _currentNumber.Value += Convert.ToDecimal(clickedButton?.Tag) * Utils.Power(10, -_currentNumber.Scale);
            }
            UpdateDisplay(_currentNumber.Value);
        });
    }

    private void PointBtn_OnClick(object sender, RoutedEventArgs e)
    {
        if (!_currentNumber.FractionalPart) {
            UpdateDisplay(_currentNumber.Value);
            Display.Text += Separator;
        }
        _currentNumber.FractionalPart = true;
    }

    // Memory operations

    private void MemClearBtn_OnClick(object sender, RoutedEventArgs e)
    {
        _memory = 0;
    }

    private void MemReadBtn_OnClick(object sender, RoutedEventArgs e)
    {
        _currentNumber.Value = _memory;
        UpdateDisplay(_currentNumber.Value);
    }

    private void MemPlusBtn_OnClick(object sender, RoutedEventArgs e)
    {
        _memory += _currentNumber.Value;
    }

    private void MemMinusBtn_OnClick(object sender, RoutedEventArgs e)
    {
        _memory -= _currentNumber.Value;
    }

    private void MemSaveBtn_OnClick(object sender, RoutedEventArgs e)
    {
        _memory = _currentNumber.Value;
    }
    
    // Clean

    private void CleanEntryBtn_OnClick(object sender, RoutedEventArgs e)
    {
        _currentNumber.Clear();
        UpdateDisplay(_currentNumber.Value);
    }
    
    private void CleanBtn_OnClick(object sender, RoutedEventArgs e)
    {
        _currentNumber.Clear();
        _result = 0;
        _operand = 0;
        _currentOperation = Operation.None;
        _isCalculationInProgress = false;
        UpdateDisplay(0);
    }
    
    private void BackspaceBtn_OnClick(object sender, RoutedEventArgs e)
    {
        if (_currentNumber.Scale > 0)
        {
            var lastDigit = _currentNumber.Value * Utils.Power(10, _currentNumber.Scale) % 10;
            _currentNumber.Value -= lastDigit * Utils.Power(10, -_currentNumber.Scale);
            _currentNumber.Scale--;
        }
        else
        {
            _currentNumber.Value = (int)(_currentNumber.Value / 10);
        }
        
        UpdateDisplay(_currentNumber.Value);
    }
    
    // Result
    
    private void ResultBtn_OnClick(object sender, RoutedEventArgs e)
    {
        Console.WriteLine(_result);
        ExceptionsWrapper(() =>
        {
            DoCalculation();
            _repeatOperations = true;
            _currentNumber.Clear();
            UpdateDisplay(_result);
        });
    }

    // Arithmetic operations (1 arg)
    
    private void NegateBtn_OnClick(object sender, RoutedEventArgs e)
    {
        ExceptionsWrapper(() =>
        {
            _currentNumber.Value *= -1.0m;
            UpdateDisplay(_currentNumber.Value);
        });
    }

    private void OneDividedByXBtn_OnClick(object sender, RoutedEventArgs e)
    {
        ExceptionsWrapper(() =>
        {
            _currentNumber.Value = 1 / _currentNumber.Value;
            UpdateDisplay(_currentNumber.Value);
        });
    }
    
    private void SquareRootBtn_OnClick(object sender, RoutedEventArgs e)
    {
        ExceptionsWrapper(() =>
        {
            _currentNumber.Value = (decimal)Math.Sqrt((double)_currentNumber.Value);
            UpdateDisplay(_currentNumber.Value);
        });
    }
    
    private void PercentBtn_OnClick(object sender, RoutedEventArgs e)
    {
        ExceptionsWrapper(() =>
        {
            _currentNumber.Value = _result / 100 * _currentNumber.Value;
            UpdateDisplay(_currentNumber.Value);
        });
    }
    
    // Arithmetic operations (2 args)
    
    private void AdditionBtn_OnClick(object sender, RoutedEventArgs e)
    {
        DoOperation(Operation.Addition);
    }

    private void SubstractionBtn_OnClick(object sender, RoutedEventArgs e)
    {
        DoOperation(Operation.Subtraction);
    }

    private void MultiplicationBtn_OnClick(object sender, RoutedEventArgs e)
    {
        DoOperation(Operation.Multiplication);
    }

    private void DivisionBtn_OnClick(object sender, RoutedEventArgs e)
    {
        DoOperation(Operation.Division);
    }

    private void ExponentiationBtn_OnClick(object sender, RoutedEventArgs e)
    {
        DoOperation(Operation.Exponentiation);
    }
}

public class Number
{
    public decimal Value { get; set; }
    public int Scale { get; set; }
    public bool FractionalPart { get; set; }

    public void Clear()
    {
        Value = 0;
        Scale = 0;
        FractionalPart = false;
    }
}

public enum Operation
{
    None,
    Addition,
    Subtraction,
    Multiplication,
    Division,
    Exponentiation,
}