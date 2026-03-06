using FluentAssertions;
using Reqnroll;

namespace CalculatorBDD.StepDefinitions;

[Binding]
public class CalculatorStepDefinitions
{
    private Calculator? _calculator;

    [Given(@"I have entered (\d+) into the calculator")]
    public void GivenIHaveEnteredIntoTheCalculator(int number)
    {
        _calculator ??= new Calculator();
        _calculator.EnterNumber(number);
    }

    [When(@"I press add")]
    public void WhenIPressAdd()
    {
        // Add is the operation that returns the total; no extra action needed
        // The calculator already accumulated numbers via EnterNumber
    }

    [Then(@"the result should be (\d+)")]
    public void ThenTheResultShouldBe(int expected)
    {
        _calculator.Should().NotBeNull();
        var actual = _calculator!.Add();
        actual.Should().Be(expected, "entered numbers should sum to {0}", expected);
    }
}
