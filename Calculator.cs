using System;
using System.ComponentModel;
using System.Numerics;

public class Calculator
{
	public void PrintWelcome()
    {
		Console.WriteLine("Welcome to the Calculator");
    }
    // Creating a method for addition
    public int Add(int num1, int num2)
    { 
        return num1 + num2;
    }
    //Creating a method for Multipilication
    public int Multiply(int a, int b = 1)
    {
        return a * b;
    }
}
