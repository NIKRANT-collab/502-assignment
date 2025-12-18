/*using System;

namespace Task1
{
    // Program will calculate the sum of all multiples of 3 and 5 from 1 to 100
   
    internal class Program
    {
        static void Main(string[] args)
        {
            
            string name; // Declaring variables
            int sum = 0;

            
            Console.Write("Enter your name: "); // This will ask the user to enter their name
            name = Console.ReadLine();

            
            Console.WriteLine("Welcome " + name + "!"); // Display welcome message with name


            for (int i = 1; i <= 100; i++) // Loop from 1 to 100
            {
                
                if (i % 3 == 0 || i % 5 == 0) // Check if i is a multiple of 3 or 5
                {
                    sum += i; // Add to sum
                }
            }

           
            Console.WriteLine("The sum of all multiples of 3 and 5 between 1 and 100 is : " + sum); // This will display the results

           
        }
    }
}*/
/*using System;

namespace Task2
{
    
    ///  This program has to accept a number from the user and display all its factors.
    
    internal class Program
    {
        static void Main(string[] args)
        {
            int number; // Declare variables
 
            Console.Write("Enter a number you want to find the factors for: "); // Input: ask user for a number
            number = Convert.ToInt32(Console.ReadLine());

            Console.Write("The factors of " + number + " are: "); // Output heading

            for (int i = 1; i <= number; i++) // Loop from 1 to the number
            {
                if (number % i == 0) // Check if i divides the number evenly
                {
                    Console.Write(i + " ");
                }
            }

        }
    }
}*/
/*using System;

namespace Task3_ArrayManipulation
{
    /// This program is supposed to accept 10 numbers from the user, store them in an array,
    /// divide each element by (index + 1), and then display the new values.
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = new int[10]; // Declare an integer array of size 10

            for (int i = 0; i < 10; i++) // Input: accept 10 numbers from the user
            {
                Console.Write("Enter number " + (i + 1) + ": ");
                numbers[i] = Convert.ToInt32(Console.ReadLine());
            }

            for (int i = 0; i < 10; i++) // Modify each element: divide by (index + 1)
            {
                numbers[i] = numbers[i] / (i + 1);
            }

            Console.Write("The new array values are: "); // Output: display the new array values
            for (int i = 0; i < 10; i++)
            {
                Console.Write(numbers[i] + " ");
            }

            
        }
    }
}
*/
/*using System;

namespace Task4_GSTCalculator
{
    // This program has to calculate GST based on whether GST is included or not.
    // If GST is NOT included then add 15% GST.
    // If GST IS included then remove GST using 3/23 formula.
    internal class Program
    {
        static void Main(string[] args)
        {
            string productName, gstIncluded; // Declaring variables
            int quantity;
            double productCost, gstAmount, finalCost, originalCost;

            Console.Write("Enter Product Name: "); // Input: Enter the product name
            productName = Console.ReadLine();

            Console.Write("Enter Product Quantity: "); // Input: Enter the quantity
            quantity = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Product Cost: "); // Input: Type in the product cost
            productCost = Convert.ToDouble(Console.ReadLine());

            Console.Write("Is GST included? (yes/no): "); // Asking if GST is included or not
            gstIncluded = Console.ReadLine().ToLower();

            if (gstIncluded == "no") // Conditional logic
            {
                gstAmount = productCost * 0.15; // Add 15% GST
                finalCost = (productCost + gstAmount) * quantity;

                Console.WriteLine("\n--- GST ADDED (15%) ---");
                Console.WriteLine("GST Amount: " + gstAmount);
                Console.WriteLine("Total Cost (with GST): " + finalCost);
            }
            else if (gstIncluded == "yes")
            {
                gstAmount = (3.0 / 23.0) * productCost;  // Remove GST using 3/23 formula
                originalCost = productCost - gstAmount;
                finalCost = originalCost * quantity;

                Console.WriteLine("\n--- GST REMOVED (3/23 Formula) ---");
                Console.WriteLine("GST Portion: " + gstAmount);
                Console.WriteLine("Original Price (GST Exclusive): " + originalCost);
                Console.WriteLine("Total Cost (GST Exclusive × Quantity): " + finalCost);
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter 'yes' or 'no'.");
            }
        }
    }
}
*/
using System;

namespace Task5_GradeCalculator
{
    // Created a student class that contains methods to calculate average and grade.
    public class Student
    {
        public double CalculateAverage(double m1, double m2, double m3, double m4) // Function to calculate average of four marks
        {
            return (m1 + m2 + m3 + m4) / 4.0;
        }

        public string GetGrade(double average) // Function to calculate grade based on average
        {
            if (average >= 80)
                return "A";
            else if (average >= 70)
                return "B";
            else if (average >= 60)
                return "C";
            else if (average >= 50)
                return "D";
            else
                return "F";
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            double maths, physics, chemistry, compSci, average; // Declaring variables
            string grade;

            Student student = new Student(); // Creating object of Student class

            try
            {
                
                Console.Write("Enter Maths marks: "); // Asking user to enter all marks
                maths = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter Physics marks: ");
                physics = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter Chemistry marks: ");
                chemistry = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter Computer Science marks: ");
                compSci = Convert.ToDouble(Console.ReadLine());

                average = student.CalculateAverage(maths, physics, chemistry, compSci); // Calculating average

                grade = student.GetGrade(average); // Getting the grade

                switch (grade) // Displaying the remarks using switch
                {
                    case "A":
                        Console.WriteLine("Excellent! Your grade is A");
                        break;

                    case "B":
                        Console.WriteLine("Good! Your grade is B");
                        break;

                    case "C":
                        Console.WriteLine("Satisfactory. Your grade is C");
                        break;

                    case "D":
                        Console.WriteLine("Pass. Your grade is D");
                        break;

                    case "F":
                        Console.WriteLine("Fail. Your grade is F");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Invalid input. Please enter numeric marks only.");
            }
        }
    }
}




