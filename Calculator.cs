namespace CalculatorBDD;

public class Calculator
{
    private int _total = 0;

    public void EnterNumber(int number) => _total += number;

    public int Add() => _total;
}
