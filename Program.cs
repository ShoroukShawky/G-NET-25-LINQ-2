using LINQ01.Models;

namespace LINQ02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //var result = Source.ProductList.OrderByDescending(p => p.UnitPrice).Take(3);
            //foreach (var p in result)
            //{
            //    Console.WriteLine(p);
            //}
            #endregion

            #region Q2
            //var result = Source.ProductList.Skip(5).Take(5);
            //foreach (var p in result)
            //{
            //    Console.WriteLine(p.ProductName);
            //}
            #endregion

            #region Q3
            //var result = Source.ProductList.OrderBy(p => p.UnitPrice).TakeWhile(p=>p.UnitPrice< 25);
            //foreach (var p in result)
            //{
            //    Console.WriteLine($"{p.ProductName} , {p.UnitPrice}");
            //}
            #endregion

            #region Q4
            //var result = Source.ProductList.Where(p => p.Category == "Seafood")
            //    .All(p => p.UnitsInStock > 0);
            //Console.WriteLine(result);
            #endregion

            #region Q5
            //int[] ids = { 3, 9, 13, 18 };

            //var result = ids.Contains(9);
            //Console.WriteLine(result);
            #endregion

            #region Q6
            //var result = Source.ProductList.GroupBy(p => p.Category);

            //foreach (var p in result)
            //{
            //    Console.WriteLine($"Group Name = {p.Key} , Count = {p.Count()}");
            //}
            #endregion

            #region Q7
            //var result = Source.ProductList.GroupBy(p => p.Category)
            //    .Select(p => new { groupName = p.Key, productName = p.Select(p => p.ProductName) });
            //foreach (var p in result)
            //{
            //    Console.WriteLine(p.groupName);

            //    foreach(var n in p.productName)
            //        Console.WriteLine($"     -{n}");
            //}
            #endregion

            #region Q8
            //var result = Source.ProductList.GroupBy(p => p.Category)
            //    .Where(p => p.Count() > 3)
            //    .Select(p => new
            //    {
            //        p.Key,
            //        count = p.Count()
            //    });
            //foreach (var p in result)
            //{
            //    Console.WriteLine(p);
            //}
            #endregion

            #region Q9
            //var result = from c in Source.CustomerList
            //             group c by c.Country into g
            //             select new
            //             {
            //                 g.Key,
            //                 count = g.Count(),
            //                 totalOrder = g.Sum(c => c.Orders.Sum(o => o.Total))
            //             };
            //foreach (var p in result)
            //{
            //    Console.WriteLine(p);
            //}
            #endregion

            #region Q10
            //var result = Source.ProductList.Sum(p => p.UnitsInStock);
            //Console.WriteLine(result);
            #endregion

            #region Q11
            //var cheapest = Source.ProductList.Min(p=>p.UnitPrice);
            //var mostExp = Source.ProductList.Max(p=>p.UnitPrice);
            //Console.WriteLine($"CHEAPEST = {cheapest} , MOST EXPENSIVE = {mostExp}");
            #endregion

            #region Q12
            //var result = Source.ProductList.GroupBy(p => p.Category).Distinct();
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item.Key);
            //}
            #endregion

            #region Q13
            //int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            //int[] setB = { 3, 6, 9, 12, 15, 13 };
            // var result = setA.Except(setB);
            //Console.WriteLine($"{string.Join("," , result)}");
            #endregion

            #region Q14
            //string[] list1 = { "Germany", "France", "UK", "Spain" };
            //string[] list2 = { "france", "SPAIN", "Italy" };

            //var list3 = list1.Except(list2 , StringComparer.OrdinalIgnoreCase);
            //Console.WriteLine($"{string.Join("," , list3)}");
            #endregion

            #region Q15
            //var result = Source.ProductList.ToDictionary(p => p.ProductID);
            //Console.WriteLine(result[18]);
            #endregion

            #region Q16
            //var result = Source.ProductList.First(p => p.UnitPrice > 50);
            //Console.WriteLine(result);
            #endregion

            #region Q17
            //var result = Source.ProductList.FirstOrDefault(p => p.UnitPrice > 500);
            //Console.WriteLine(result);
            #endregion

            #region Q18
            //var mul = Enumerable.Range(1, 12);
            //foreach (var i in mul)
            //{
            //    Console.WriteLine($"{i} * 7 = {i*7}");
            //}
            #endregion

            #region Q19
            //var even = Enumerable.Range(1,30).Where(n=> n % 2 == 0);
            //foreach (var n in even)
            //{
            //    Console.WriteLine(n);
            //}
            #endregion

            #region Q20
            //var product = Source.ProductList.Take(3).Select(p => p.ProductName);
            //var customer = Source.CustomerList.Take(3).Select(c => c.CompanyName);

            //var result = product.Concat(customer);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Q21
            var result = Source.ProductList.Zip(Source.CustomerList, (p, c) => new { p.ProductName, c.CompanyName });
            foreach (var item in result)
            { 
                Console.WriteLine($"- {item.ProductName} Sold to {item.CompanyName}");
            }
            #endregion
        }
    }
}
