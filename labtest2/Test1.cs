using System;
using System.Collections.Generic;
using System.Linq;

namespace Labtest2
{
    // 1
    public class StringArrayOperations
    {
        public static string FindLastLongestString(string[] strings)
        {
            if (strings == null || strings.Length == 0)
                throw new ArgumentException("Массив не может быть пустым");

            string result = strings[0];
            for (int i = 1; i < strings.Length; i++)
            {
                if (strings[i].Length >= result.Length)
                    result = strings[i];
            }
            return result;
        }
    }

    // 2
    public class UniqueListOperations
    {
        public static List<int> ProcessUniqueList(List<int> numbers)
        {
            if (numbers == null)
                throw new ArgumentException("Список не может быть null");

            return numbers.Distinct().OrderBy(x => x).ToList();
        }
    }

    // 3
    public class EllipsoidOperations
    {
        public static double CalculateMass(double a, double b, double c, double density, int precision)
        {
            if (a <= 0 || b <= 0 || c <= 0)
                throw new ArgumentException("Радиусы должны быть положительными");

            if (density <= 0)
                throw new ArgumentException("Плотность должна быть положительной");

            double volume = (4.0 / 3.0) * Math.PI * a * b * c;
            double mass = density * volume;
            return Math.Round(mass, precision);
        }
    }

    // 4
    public class Apartment
    {
        public double LivingArea { get; set; }
        public double TotalArea { get; set; }

        public Apartment(double livingArea, double totalArea)
        {
            if (livingArea > totalArea)
                throw new ArgumentException("Жилая площадь не может быть больше общей");

            LivingArea = livingArea;
            TotalArea = totalArea;
        }

        public double CalculateLivingAreaPercentage()
        {
            return (LivingArea / TotalArea) * 100;
        }

        public double CalculateNonLivingArea()
        {
            return TotalArea - LivingArea;
        }

        public double CalculateAreaPerPerson(int peopleCount)
        {
            if (peopleCount <= 0)
                throw new ArgumentException("Количество человек должно быть положительным");

            return LivingArea / peopleCount;
        }
    }

    //
    [TestClass]
    public class AllTasksTests
    {
        // тест 1
        [TestMethod]
        public void FindLastLongestString_Test()
        {
            string[] strings = { "cat", "dog", "elephant", "bird" };
            string result = StringArrayOperations.FindLastLongestString(strings);
            Assert.AreEqual("elephant", result);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void FindLastLongestString_EmptyArray_ThrowsException()
        {
            string[] strings = { };
            StringArrayOperations.FindLastLongestString(strings);
        }

        // тест 2
        [TestMethod]
        public void ProcessUniqueList_Test()
        {
            List<int> numbers = new List<int> { 5, 2, 8, 2, 5, 1 };
            List<int> result = UniqueListOperations.ProcessUniqueList(numbers);
            CollectionAssert.AreEqual(new List<int> { 1, 2, 5, 8 }, result);
        }

        // тест 3
        [TestMethod]
        public void CalculateMass_Test()
        {
            double result = EllipsoidOperations.CalculateMass(1, 1, 1, 1, 2);
            double expected = (4.0 / 3.0) * Math.PI;
            Assert.AreEqual(Math.Round(expected, 2), result);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CalculateMass_NegativeRadius_ThrowsException()
        {
            EllipsoidOperations.CalculateMass(-1, 2, 3, 1, 2);
        }

        // тест 4
        [TestMethod]
        public void Apartment_Test()
        {
            Apartment apartment = new Apartment(50, 80);
            Assert.AreEqual(62.5, apartment.CalculateLivingAreaPercentage());
            Assert.AreEqual(30, apartment.CalculateNonLivingArea());
            Assert.AreEqual(25, apartment.CalculateAreaPerPerson(2));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Apartment_LivingAreaGreaterThanTotal_ThrowsException()
        {
            new Apartment(100, 80);
        }
    }
}