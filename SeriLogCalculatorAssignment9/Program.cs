using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeriLogCalculatorAssignment9
{
    internal class Program
    {
        static void Main(string[] args)
        {
          
                // ✅ Step 1: Configure Serilog
                Log.Logger = new LoggerConfiguration()
                    .MinimumLevel.Debug()
                    .WriteTo.Console()
                    .WriteTo.File("logs/calculator.log", rollingInterval: RollingInterval.Day)
                    .CreateLogger();

                try
                {
                    Log.Information("Calculator started.");

                    // ✅ Step 2: Get user inputs
                    Console.Write("Enter first number: ");
                    double num1 = Convert.ToDouble(Console.ReadLine());
                    Log.Information("First number entered: {Num1}", num1);

                    Console.Write("Enter second number: ");
                    double num2 = Convert.ToDouble(Console.ReadLine());
                    Log.Information("Second number entered: {Num2}", num2);

                    Console.Write("Enter operator (+, -, *, /): ");
                    string op = Console.ReadLine();
                    Log.Information("Operator entered: {Operator}", op);

                    // ✅ Step 3: Perform the operation
                    double result = 0;
                    bool validOperation = true;

                    switch (op)
                    {
                        case "+":
                            result = num1 + num2;
                            break;
                        case "-":
                            result = num1 - num2;
                            break;
                        case "*":
                            result = num1 * num2;
                            break;
                        case "/":
                            if (num2 == 0)
                            {
                                Log.Error("Divide by zero attempted: {Num1} / {Num2}", num1, num2);
                                throw new DivideByZeroException("Cannot divide by zero.");
                            }
                            result = num1 / num2;
                            break;
                        default:
                            Log.Warning("Invalid operator entered: {Operator}", op);
                            validOperation = false;
                            break;
                    }

                    // ✅ Step 4: Display result
                    if (validOperation)
                    {
                        Console.WriteLine($"Result: {result}");
                        Log.Information("Calculation successful. Result = {Result}", result);
                    }
                    else
                    {
                        Console.WriteLine("Invalid operator. Please use +, -, *, or /.");
                    }
                }
                catch (FormatException ex)
                {
                    Log.Error(ex, "Invalid number format entered.");
                    Console.WriteLine("Error: Please enter valid numeric values.");
                }
                catch (DivideByZeroException ex)
                {
                    Log.Error(ex, "Attempted to divide by zero.");
                    Console.WriteLine(ex.Message);
                }
                catch (Exception ex)
                {
                    Log.Fatal(ex, "An unexpected error occurred.");
                    Console.WriteLine("An unexpected error occurred.");
                }
                finally
                {
                    Log.Information("Calculator session ended.");
                    Log.CloseAndFlush();
                }
            
        }
    }
}
