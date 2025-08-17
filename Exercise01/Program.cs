using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1.to Add / Sum Two Numbers.
            Add();
            //2.to Swap Values of Two Variables.
            Swap();
            //3.to Multiply two Floating Point Numbers
            Multiply();
            //4.to convert feet to meter
            Feet_to_meter();
            //5.to convert Celsius to Fahrenheit and vice versa
            Celsius_to_Fahrenheit();
            //6.to find the Size of data types
            Size_of_data_types();
            //7.to Print ASCII Value(tip: read character, print number of this char)
            ASCII_Value();
            //8.to Calculate Area of Circle
            Area_of_Circle();
            //9.to Calculate Area of Square
            Area_of_Square();
            //10.to convert days to years, weeks and days
            Days_to_ywd();
        }

        static void Add()
        {
            Console.WriteLine("1.to Add / Sum Two Numbers.");
            float a, b;

            Console.Write("a = ");
            a = int.Parse(Console.ReadLine());

            Console.Write("b = ");
            b = int.Parse(Console.ReadLine());

            Console.WriteLine($"{a} + {b} = {a + b}");
        }

        static void Swap()
        {
            Console.WriteLine("2.to Swap Values of Two Variables.");

            Console.Write("1st variable: ");
            string a = Console.ReadLine();
            Console.Write("2nd variable: ");
            string b = Console.ReadLine();

            Console.WriteLine("before swapping");
            Console.WriteLine($"1st variable: {a}, 2nd variable: {b}");

            string temp = a;
            a = b;
            b = temp;
            Console.WriteLine("after swapping");
            Console.WriteLine($"1st variable: {a}, 2nd variable: {b}");
        }

        static void Multiply()
        {
            Console.WriteLine("3.to Multiply two Floating Point Numbers");

            float a, b;

            Console.Write("a = ");
            a = float.Parse(Console.ReadLine());

            Console.Write("b = ");
            b = float.Parse(Console.ReadLine());

            Console.WriteLine($"a * b = {a * b}");
        }

        static void Feet_to_meter()
        {
            Console.WriteLine("4.to convert feet to meter");

            float input, output;
            Console.Write("how many feet u wanna convert into meter: ");
            input = int.Parse(Console.ReadLine());

            // Explicitly cast the result to float
            // 1 foot = 0.3048 meter
            output = (float)(input * 0.3048);
            Console.WriteLine($"{input}ft = {output}m.");
        }

        static void Celsius_to_Fahrenheit()
        {
            Console.WriteLine("5.to convert Celsius to Fahrenheit and vice versa");
            double C_input, F_input;
            double F_output, C_output;

            Console.WriteLine("convert °C to °F");
            Console.Write("your Celsius degree is ");
            C_input = int.Parse(Console.ReadLine());

            //°F = (°C × 1.8) + 32
            F_output = C_input * 1.8 + 32;
            Console.WriteLine($"{C_input}°C = {F_output}°F");


            Console.WriteLine("convert °F to °C");
            Console.Write("your Fahrenheit degree is ");
            F_input = int.Parse(Console.ReadLine());

            //°C = (°F – 32) / 1.8
            C_output = (F_input - 32) / 1.8;
            Console.WriteLine($"{F_input}°F = {C_output}°C");
        }

        static void Size_of_data_types()
        {
            Console.WriteLine("6.to find the Size of data types");
            Console.WriteLine($"byte:    {sizeof(byte)} bytes");
            Console.WriteLine($"short:   {sizeof(short)} bytes");
            Console.WriteLine($"int:     {sizeof(int)} bytes");
            Console.WriteLine($"long:    {sizeof(long)} bytes");

            Console.WriteLine($"float:   {sizeof(float)} bytes");
            Console.WriteLine($"double:  {sizeof(double)} bytes");
            Console.WriteLine($"decimal: {sizeof(decimal)} bytes");

            Console.WriteLine($"char:    {sizeof(char)} bytes");
            Console.WriteLine($"bool:    {sizeof(bool)} bytes");
        }

        static void ASCII_Value()
        {
            Console.WriteLine("7.Print ASCII Value(tip: read character, print number of this char)");
            Console.Write("enter any characters: ");
            char c = char.Parse(Console.ReadLine());

            Console.WriteLine((int)c);
        }

        static void Area_of_Circle()
        {
            Console.WriteLine("8. to Calculate Area of Circle");
            double radius = double.Parse(Console.ReadLine());

            Console.WriteLine($"Area = {Math.PI * radius * radius}");
        }

        static void Area_of_Square()
        {
            Console.WriteLine("9. to Calculate Area of Square");
            Console.Write("a = ");
            double a = double.Parse(Console.ReadLine());

            Console.WriteLine($"Area = {a * a}");
        }

        static void Days_to_ywd()
        {
            Console.WriteLine("10.to convert days to years, weeks and days");
            int input, year, week, day;

            do
            {
                Console.Write("number of days: ");
            } while (!int.TryParse(Console.ReadLine(), out input) || input <= 0);
            //375 days = 1 year (365) 1 week (7) 3 days (3)
            //64 days = 9 weeks (63) 1 day (1)
            //6 days = 6 days (6)
            year = input / 365;
            week = (input % 365) / 7;
            day = input - year * 365 - week * 7;

            if (year > 0)
            {
                Console.Write($"{input} = {year} year(s) ");
            }
            if (week > 0)
            {
                Console.Write($"{week} week(s) ");
            }
            Console.Write($"{day} day(s) ");
        }

    }
}