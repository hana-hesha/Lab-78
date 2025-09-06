//File Name:Lab 78
//Author: Eng. Hana Hesham
//Version: 1
//purpose: a c# program that calculates the sum of all integers from 1 to a number provided by the user.
//Date: 9\6

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_78
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int number, sum=0;
            Console.WriteLine("Please Enter a number: ");
            number = int.Parse(Console.ReadLine());

            for (int i = 1; i <= number; ++i) 
            {
               sum += i;
            }
            Console.WriteLine("The sum of the numbers from 1 to " +number + " is "+sum);

        }
    }
}
