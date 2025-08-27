using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.X86;
using System.Security.Cryptography;
using System.Threading;
using System.Xml.Linq;
using static C44_G01_LINQ02.ListGenerators;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace C44_G01_LINQ02
{
    public class Program
    {
        static void Main(string[] args)
        {
            ///////////////////////////////////////////////////////////////////////////////////////
            #region  LINQ - Element Operators
            Console.WriteLine("********************LINQ - Element Operators***********************");

            //1.Get first Product out of Stock
            Console.WriteLine("----------------------------------------------");
            Console.WriteLine("1-first Product out of Stock :");
            var Result_E1 = ProductList.FirstOrDefault(p => p.UnitsInStock == 0);
            Console.WriteLine(Result_E1);

            //2.Return the first product whose Price > 1000, unless there is no match, in which case null is returned.
            Console.WriteLine("----------------------------------------------");
            Console.WriteLine("first product whose Price > 1000 :");
            var Result_E2 = ProductList.FirstOrDefault(p => p.UnitPrice > 1000);
            if (Result_E2 == null) { Console.WriteLine("NO product  Price > 1000"); }
            else { Console.WriteLine(Result_E2); }

            //3.Retrieve the second number greater than 5
            Console.WriteLine("----------------------------------------------");
            Console.WriteLine("second number greater than 5 IS ");
            int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            List<int> list_temp = new List<int>();
            foreach (int elem in Arr)
            {
                if (elem > 5)
                { list_temp.Add(elem); }
            }
            list_temp.Sort();
            int[] arr_temp = new int[list_temp.Count()];
            arr_temp = list_temp.ToArray();
            Console.WriteLine($"{arr_temp[1]}");


            #endregion
            //======================================================

            #region MyRegion  LINQ - Aggregate Operators
            Console.WriteLine("********************************* LINQ - Aggregate Operators**********************************");
            Console.WriteLine("----------------------------------------------");
            //1.Uses Count to get the number of odd numbers in the array
            int[] Arr2 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var Result_AG1 = Arr2.Count(e => e % 2 == 1);
            Console.WriteLine("1-the number of odd numbers in the array IS " + Result_AG1);


            //2.Return a list of customers and how many orders each has.
            Console.WriteLine("----------------------------------------------");
            //int Result_AG2 = CustomerList.SelectMany(c => c.Orders).Count();
            var Result_AG2 = from C in CustomerList
                                 //group C by C.
                                 //into Cust
                             select new
                             {
                                 Customer_Name = C.CustomerName,
                                 Orders_Count = C.Orders.Count(),
                             };
            Console.WriteLine("2-customers and how many orders each has ");
            foreach (var elem in Result_AG2)
            {
                Console.WriteLine(elem);
            }


            //3.Return a list of categories and how many products each has
            Console.WriteLine("----------------------------------------------");
            Console.WriteLine("3-list of categories and how many products each has");
            var Result_AG3 = from P in ProductList
                             group P by P.Category
                         into Cat

                             select new
                             {
                                 CatName = Cat.Key,
                                 Products_Count = Cat.Count(),
                             };
            foreach (var elem in Result_AG3)
            {
                Console.WriteLine(elem);
            }

            //4.Get the total of the numbers in an array.
            Console.WriteLine("----------------------------------------------");
            int[] Arr3 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            int Result_E4 = Arr3.Sum();
            Console.WriteLine("4-total of the numbers in an array " + Result_E4);


            //5.Get the total number of characters of all words in dictionary_english.txt(Read dictionary_english.txt into Array of String First).
            Console.WriteLine("----------------------------------------------");
            int Result_E5 = Dic_Eng.Count();
            Console.WriteLine("5-total number of characters of all words in dictionary_english " + Result_E5);

            //6.Get the length of the shortest word in dictionary_english.txt(Read dictionary_english.txt into Array of String First).
            Console.WriteLine("----------------------------------------------");
            string[] Result_E6 = Dic_Eng.ToArray();
            Console.WriteLine("6-length of the shortest word in dictionary_english " + Result_E6.Min().Length);


            //7.Get the length of the longest word in dictionary_english.txt(Read dictionary_english.txt into Array of String First).
            Console.WriteLine("----------------------------------------------");
            Console.WriteLine("7-length of the longest word in dictionary_english " + Result_E6.Max().Length);



            //8.Get the average length of the words in dictionary_english.txt(Read dictionary_english.txt into Array of String First).
            Console.WriteLine("----------------------------------------------");
            Console.WriteLine("8-average length  word in dictionary_english " + Result_E6.Average(D => D.Length));

            //9.Get the total units in stock for each product category.??????
            Console.WriteLine("----------------------------------------------");
            var Resulr_E9 = from p in ProductList
                            group p by p.Category
                            into catg
                            select new
                            {
                                category = catg.Key,
                                total_unit = catg.Count(),
                            };

            Console.WriteLine("total units in stock for each product category");
            foreach (var elem in Resulr_E9)
            {
                Console.WriteLine(elem);
            }

            //10.Get the cheapest price among each category's products
            Console.WriteLine("----------------------------------------------");
            var Resulr_E10 = ProductList.Select(p => p.UnitPrice).Min();
            Console.WriteLine("the cheapest price among each category's products " + Resulr_E10);

            //11.Get the products with the cheapest price in each category(Use Let)
            Console.WriteLine("----------------------------------------------");
            var Resulr_E11 = from p in ProductList
                             group p by p.Category
                            into Catg
                             select new
                             {
                                 catgeory = Catg.Key,
                                 price = Catg.Min(p => p.UnitPrice),
                             };
            Console.WriteLine("the products with the cheapest price in each category");
            foreach (var elem in Resulr_E11)
            {
                Console.WriteLine(elem);
            }


            //12.Get the most expensive price among each category's products.
            Console.WriteLine("----------------------------------------------");
            var Resulr_E12 = ProductList.Max(p => p.UnitPrice);
            Console.WriteLine("the most expensive price among each category's products." + Resulr_E12);

            //13.Get the products with the most expensive price in each category.
            Console.WriteLine("----------------------------------------------");
            var Resulr_E13 = from p in ProductList
                             group p by p.Category
                            into Catg
                             select new
                             {
                                 catgeory = Catg.Key,
                                 Expensive_Price = Catg.Max(p => p.UnitPrice),
                             };
            Console.WriteLine("the most expensive price among each category's products.");
            foreach (var elem in Resulr_E13)
            {
                Console.WriteLine(elem);
            }


            //14.Get the average price of each category's products 
            Console.WriteLine("----------------------------------------------");
            var Resulr_E14 = from p in ProductList
                             group p by p.Category
                            into Catg
                             select new
                             {
                                 catgeory = Catg.Key,
                                 Avarg_Price = Catg.Average(p => p.UnitPrice),
                             };
            Console.WriteLine("the average price of each category's products .");
            foreach (var elem in Resulr_E14)
            {
                Console.WriteLine(elem);
            }

            #endregion

            //==============================================================


            #region LINQ - Set Operators
            Console.WriteLine("********************************* LINQ - Set Operators **********************************");

            //1.Find the unique Category names from Product List
            Console.WriteLine("----------------------------------------------");
            var Result_S1 = ProductList.Select(p => p.Category).Distinct();
            Console.WriteLine("the unique Category names from Product List Are");
            foreach (var item in Result_S1)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("----------------------------------------------");
            //2.Produce a Sequence containing the unique first letter from both product and customer names.
            var Result_S2 = ProductList.Select(p => p.ProductName.Substring(0, 1)).Union(CustomerList.Select(c => c.CustomerName.Substring(0, 1)));
            Console.WriteLine("Sequence containing the unique first letter from both product and customer names");
            foreach (var item in Result_S2)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("----------------------------------------------");
            //3.Create one sequence that contains the common first letter from both product and customer names.
            var Result_S3 = ProductList.Select(p => p.ProductName.Substring(0, 1)).Intersect(CustomerList.Select(c => c.CustomerName.Substring(0, 1)));
            Console.WriteLine("sequence that contains the common first letter from both product and customer names");
            foreach (var item in Result_S3)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("----------------------------------------------");
            //4.Create one sequence that contains the first letters of product names that are not also first letters of customer names.
            var Result_S4 = ProductList.Select(p => p.ProductName.Substring(0, 1)).Except(CustomerList.Select(c => c.CustomerName.Substring(0, 1)));
            Console.WriteLine("sequence that contains the first letters of product names that are not also first letters of customer names.");
            foreach (var item in Result_S4)
            {
                Console.WriteLine(item);
            }


            Console.WriteLine("----------------------------------------------");
            //5.Create one sequence that contains the last Three Characters in each name of all customers and products, including any duplicates
            var Result_S5 = ProductList.Select(p => p.ProductName.Substring(0, 3)).Concat(CustomerList.Select(c => c.CustomerName.Substring(0, 3)));
            Console.WriteLine("sequence that contains the last Three Characters in each name of all customers and products, including any duplicates.");
            foreach (var item in Result_S5)
            {
                Console.WriteLine(item);
            }

            #endregion


            #region  LINQ - Partitioning Operators
            Console.WriteLine("********************************* LINQ - Partitioning Operators **********************************");

            //1.Get the first 3 orders from customers in Washington ???????
            var Result_P1 = CustomerList.Where(c => c.City == "Washington").Select(c => c.Orders).Take(3);
            Console.WriteLine("first 3 orders from customers in Washington");
            foreach (var item in Result_P1)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("----------------------------------------------");
            //2.Get all but the first 2 orders from customers in Washington.??????????
            var Result_P2 = CustomerList.Where(c => c.City == "Washington").Select(c => c.Orders).Except(CustomerList.Where(c => c.City == "Washington").Select(c => c.Orders).Take(3));
            Console.WriteLine("all but the first 2 orders from customers in Washington");
            foreach (var item in Result_P2)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("----------------------------------------------");
            //3.Return elements starting from the beginning of the array until a number is hit that is less than its position in the array.
            int[] numbers_p1 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var Result_P3 = numbers_p1.TakeWhile(n => n < (numbers_p1.ElementAt(n)));
            Console.WriteLine("elements starting from the beginning of the array until a number is hit that is less than its position");
            foreach (var item in Result_P3)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("----------------------------------------------");

            // 4.Get the elements of the array starting from the first element divisible by 3.
            int[] numbers_p2 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var Result_P4 = numbers_p2.Reverse().TakeWhile(n => n % 3 == 0);
            Console.WriteLine(" the elements of the array starting from the first element divisible by 3");
            foreach (var item in Result_P4)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("----------------------------------------------");
            //5.Get the elements of the array starting from the first element less than its position.
            int[] numbers_p3 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var Result_P5 = numbers_p2.TakeWhile(n => n < numbers_p3.ElementAt(n));
            Console.WriteLine(" the elements of the array starting from the first element less than its position");
            foreach (var item in Result_P5)
            {
                Console.WriteLine(item);
            }
            #endregion


            #region LINQ - Quantifiers
            Console.WriteLine("********************************* LINQ - Quantifiers **********************************");
            //1.Determine if any of the words in dictionary_english.txt(Read dictionary_english.txt into Array of String First) contain the substring 'ei'.
            bool Result_Q1=Dic_Eng.Where(e=>e.Length>2).Any(e=>e.Substring(0,2)=="ei");
            Console.WriteLine(Result_Q1);

            Console.WriteLine("--------------------------------------------------------------------------");

            //2.Return a grouped a list of products only for categories that have at least one product that is out of stock.
            bool Result_Q2 =ProductList.Where(p=>p.UnitsInStock==0).GroupBy(p=>p.Category).Any();
            Console.WriteLine(Result_Q2);

            Console.WriteLine("--------------------------------------------------------------------------");
            //3.Return a grouped a list of products only for categories that have all of their products in stock.
            bool Result_Q3 = ProductList.All(p => p.UnitsInStock == 0);
            Console.WriteLine(Result_Q3);
            #endregion


            #region  LINQ – Grouping Operators
            Console.WriteLine("********************************* LINQ – Grouping Operators **********************************");

            //1.Use group by to partition a list of numbers by their remainder when divided by 5
            List<int> numbers = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
            
            var Result_G1 = numbers.Where(n=>n%5==1).GroupBy(numbers.Contains);
            foreach (var n in Result_G1)
            {
                Console.WriteLine(n);
            }
            Console.WriteLine("--------------------------------------------------------------------------");
            #endregion
            //////////////////////////////////////////////////////////////////////////////////////
        }
    }
}
