using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Temper
{
    public class BaseConverter
    {          
            // Метод для конвертации температуры  
            public double Convert(double celsius, string scale)
            {
                if (scale == "K")
                {
                    return Kelvin(celsius);
                }
                else if (scale == "F")
                {
                    return Fahrenheit(celsius);
                }
                else
                {
                    throw new ArgumentException("Неизвестный тип конвертации. Используйте 'K' или 'F'.");
                }
            }

            // Конвертация в Кельвины  
            private double Kelvin(double celsius)
            {
                return celsius + 273.15;
            }

            // Конвертация в Фаренгейты  
            private double Fahrenheit(double celsius)
            {
                return (celsius * 9 / 5) + 32;
            }
        }

        internal class Program
        {
            static void Main(string[] args)
            {
                Console.Write("Введите температуру в градусах Цельсия: ");
                double celsius = double.Parse(Console.ReadLine());

                Console.Write("Выберите тип конвертации (K - Кельвины, F - Фаренгейты): ");
                string choice = Console.ReadLine().ToUpper();

                BaseConverter converter = new BaseConverter();

            try
            {
                double result = converter.Convert(celsius, choice);

                if (choice == "K")
                    Console.WriteLine($"{celsius}°C = {result:F2} K");
                else
                    Console.WriteLine($"{celsius}°C = {result:F2} °F");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }

            Console.ReadKey();
            }
        }
    }
