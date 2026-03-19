using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace OOP
{
    /// <summary>
    /// This program finds the greatest among three numbers by comparing them step by step.
    /// </summary>
    public class TenProgram
    {
        public void GreatestNo()
        {
            Console.WriteLine("Enter the first number:");
            var firstNumber = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter the second number:");
            var secondNumber = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter the third number:");
            var thirdNumber = int.Parse(Console.ReadLine());

            if (firstNumber >= secondNumber && firstNumber >= thirdNumber)
            {
                Console.WriteLine("Greatest number is " + firstNumber);
            }
            else if (secondNumber >= firstNumber && secondNumber >= thirdNumber)
            {
                Console.WriteLine("Greatest number is " + secondNumber);
            }
            else
            {
                Console.WriteLine("Greatest number is " + thirdNumber);
            }
        }

        public void PrimeNumber()
        {
            Console.WriteLine("ener any numebr ");
            var number = int.Parse(Console.ReadLine());

            bool isprime = true;
            if (number <= 1)
            {

                isprime = false;
            }
            else
            {
                for (int i = 2; i <= number / 2; i++)
                {
                    if (number % i == 0)
                    {
                        isprime = false;
                        break;
                    }
                }
            }

            if (isprime)
            {
                Console.WriteLine("Number is prime: " + number);
            }
            else
            {
                Console.WriteLine("Number is not prime: " + number);
            }

        }
    
     public void reverseString()
        {
            Console.WriteLine("enter any strign");
         var text=Console.ReadLine();

            var result = "";


            for(int i=text.Length-1;i>=0;i--)
            {
                result=result+text[i];  
            }
            Console.WriteLine(result);

        }
        public void ReverseNumber()
        {
            Console.WriteLine("Enter a number:");
            int number = int.Parse(Console.ReadLine());

            int reverse = 0;

            while (number > 0)
            {
                int digit = number % 10;
                reverse = reverse * 10 + digit;
                number = number / 10;
            }

            Console.WriteLine("Reversed number: " + reverse);
        }


        public void VowelCount()
        {
            Console.WriteLine("Enter any string:");
            string text = Console.ReadLine().ToLower();

            int count = 0;

            foreach (char c in text)
            {
                if (c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u')
                {
                    count++;
                }
            }

            Console.WriteLine("Number of vowels: " + count);
        }

    }
}
