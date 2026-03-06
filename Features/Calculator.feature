Feature: Calculator
	In order to avoid mistakes
	As a user
	I want to add two numbers

Scenario: Add two positive numbers
	Given I have entered 5 into the calculator
	And I have entered 14 into the calculator
	When I press add
	Then the result should be 19
