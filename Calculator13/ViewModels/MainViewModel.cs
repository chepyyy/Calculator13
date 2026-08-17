using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.VisualBasic;

namespace Calculator13.ViewModels;

public partial class MainViewModel : ViewModelBase
{

    char[] Operations = { '+', '-', '\U00000078', '÷' };
    private string Base13Digits = "0123456789ABC";
    private string FirstOperand;
    private string SecondOperand;
    private int OperationID;
    private int OperationPos;
    [ObservableProperty] public partial string? TextAreaLog { get; set; } = "";
    [ObservableProperty] public partial string? OperationLine { get; set; } = "";

    [RelayCommand]
    public void ClearLogPanel()
    {
        TextAreaLog = "";
        OperationLine="";
    }

    [RelayCommand]
    public void NumberButtonClick(string Symbol)
    {
        OperationLine += Symbol;
    }

    [RelayCommand]
    public void OperationButtonClick((string Symbol, int OperationId) args)
    {
        switch (args.OperationId)
        {
            case 0:
            case 2:
            case 3:
                if (OperationLine.Count() > 0)
                {
                    OperationSwap(args); break;
                }
                else break;

            case 1:
                if (OperationLine.Count() == 0)
                {
                    OperationLine += new string(Operations[args.OperationId], 1); break;
                }
                else if (OperationLine.Count() > 0)
                {
                    OperationSwap(args); break;
                }
                else break;

            case 4:
                if (OperationLine.Count() == OperationPos + 2 && OperationPos != 0)
                {
                    OperationLine = OperationLine.Remove(OperationLine.Length - 3);
                    OperationPos = 0;
                    break;
                }
                else
                {
                    OperationLine = OperationLine.Remove(OperationLine.Length - 1); break;
                }

            case 5: OperationLine = ""; OperationPos = 0; break;
            case 6:
                if (OperationLine.Count() > 0)
                {
                    ExtractOperands();
                    var OpResult = DoOperation(FirstOperand, OperationID, SecondOperand);
                    TextAreaLog += OperationLine + "\n" + "= " + OpResult + "\n";
                    OperationLine = OpResult;
                    OperationPos = 0;
                }
                break;
        }
    }

    private void OperationSwap((string Symbol, int OperationId) args)
    {
        if (OperationPos == 0)
        {
            OperationLine += " " + args.Symbol + " ";
            OperationPos = OperationLine.Count() - 2;
            OperationID = args.OperationId;
        }
        else
        {
            char[] OpString = OperationLine.ToCharArray();
            OpString[OperationPos] = Operations[args.OperationId];
            OperationID = args.OperationId;
            OperationLine = new string(OpString);
        }
    }
    private void ExtractOperands()
    {
        var operands = OperationLine.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        FirstOperand = operands[0];
        SecondOperand = operands[2];
    }
    private string DoOperation(string FirstOperand, int OperationId, string SecondOperand)
    {
        Int64 firstOP = Base13ToInt(FirstOperand.ToUpper().Trim());
        Int64 secondOP = Base13ToInt(SecondOperand.ToUpper().Trim());
        Int64 OperationResult;
        try
        {
            checked
            {
                switch (OperationId)
                {
                    case 0: OperationResult = firstOP + secondOP; return IntToBase13(OperationResult);
                    case 1: OperationResult = firstOP - secondOP; return IntToBase13(OperationResult);
                    case 2: OperationResult = firstOP * secondOP; return IntToBase13(OperationResult);
                    case 3: OperationResult = firstOP / secondOP; return IntToBase13(OperationResult);
                    default: return "Error";

                }
            }
        }
        catch (OverflowException)
        {
            return "OVERFLOW";
        }
        catch (DivideByZeroException)
        {
            return "Деление на 0";
        }


    }

    private Int64 Base13ToInt(string String)
    {
        bool isNegative = String[0] == '-';
        if (isNegative) String = String.Substring(1);
        Int64 result = 0;
        Int64 power = 1;

        for (int i = String.Length - 1; i >= 0; i--)
        {
            char Digit = String[i];
            int value = Base13Digits.IndexOf(Digit);
            result += value * power;
            if (i > 0) power *= 13;
        }
        if (isNegative) result = -result;
        return checked(result);
    }

    private string IntToBase13(Int64 operand)
    {
        StringBuilder result = new StringBuilder();
        bool isNegative = operand < 0;
        long value = Math.Abs((long)operand);

        if (operand == 0) return "0";

        while (value > 0)
        {
            int remainder = (int)(value % 13);
            result.Insert(0, Base13Digits[remainder]);
            value /= 13;
        }

        if (isNegative) result.Insert(0, '-');

        return result.ToString().ToUpper();
    }
}
