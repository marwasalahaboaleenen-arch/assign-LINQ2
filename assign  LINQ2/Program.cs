namespace assign__LINQ2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var products = new List<Product>
        {
            new Product{ ProductID=1, ProductName="Laptop", UnitPrice=1200, UnitsInStock=10, Category="Electronics"},
            new Product{ ProductID=2, ProductName="Phone", UnitPrice=800, UnitsInStock=5, Category="Electronics"},
            new Product{ ProductID=3, ProductName="TV", UnitPrice=600, UnitsInStock=0, Category="Electronics"},
            new Product{ ProductID=4, ProductName="Fish", UnitPrice=20, UnitsInStock=50, Category="Seafood"},
            new Product{ ProductID=5, ProductName="Shrimp", UnitPrice=30, UnitsInStock=0, Category="Seafood"},
            new Product{ ProductID=6, ProductName="Bread", UnitPrice=5, UnitsInStock=100, Category="Food"},
            new Product{ ProductID=7, ProductName="Milk", UnitPrice=10, UnitsInStock=20, Category="Food"},
            new Product{ ProductID=8, ProductName="Cheese", UnitPrice=25, UnitsInStock=15, Category="Food"},
            new Product{ ProductID=18, ProductName="Camera", UnitPrice=300, UnitsInStock=8, Category="Electronics"}
        };

            var customers = new List<Customer>
        {
            new Customer{ CustomerName="A", Country="Germany", TotalOrderValue=1000 },
            new Customer{ CustomerName="B", Country="France", TotalOrderValue=500 },
            new Customer{ CustomerName="C", Country="Germany", TotalOrderValue=700 },
            new Customer{ CustomerName="D", Country="UK", TotalOrderValue=300 }
        };
            
            #region Q1

           
            //Console.WriteLine("1. Top 3 Expensive:");
            //var q1 = products.OrderByDescending(p => p.UnitPrice).Take(3);
            //foreach (var p in q1) Console.WriteLine(p.ProductName);
            #endregion
            
            #region Q2
            //Console.WriteLine("\n2. Page 2:");
            //var q2 = products.Skip(5).Take(5);
            //foreach (var p in q2) Console.WriteLine(p.ProductName);
            #endregion
            
            #region Q3
            //Console.WriteLine("\n3. Price < 25:");
            //var q3 = products.OrderBy(p => p.UnitPrice).TakeWhile(p => p.UnitPrice < 25);
            //foreach (var p in q3) Console.WriteLine(p.ProductName);
            #endregion
            
            #region Q4
            //Console.WriteLine("\n4. All Seafood In Stock:");
            //bool q4 = products.Where(p => p.Category == "Seafood").All(p => p.UnitsInStock > 0);
            //Console.WriteLine(q4);
            #endregion
            
            #region Q5
            //Console.WriteLine("\n5. Contains 9:");
            //int[] ids = { 3, 9, 13, 18 };
            //Console.WriteLine(ids.Contains(9));
            #endregion
            
            #region Q6
            //Console.WriteLine("\n6. Group Count:");
            //var q6 = products.GroupBy(p => p.Category);
            //foreach (var g in q6)
            //Console.WriteLine($"{g.Key} -> {g.Count()}");
            #endregion
            
            #region Q7
            //Console.WriteLine("\n7. Group Names:");
            //var q7 = products.GroupBy(p => p.Category);
            //foreach (var g in q7)
            //{
            //    Console.WriteLine(g.Key);
            //    foreach (var name in g.Select(x => x.ProductName))
            //        Console.WriteLine("  " + name);
            //}
            #endregion
            
            #region Q8
            //Console.WriteLine("\n8. Categories >3:");
            //var q8 = products.GroupBy(p => p.Category)
            //                 .Where(g => g.Count() > 3);
            //foreach (var g in q8) Console.WriteLine(g.Key);
            #endregion
            
            #region Q9
            //Console.WriteLine("\n9. Customer Group:");
            //var q9 = from c in customers
            //         group c by c.Country into g
            //         select new
            //         {
            //             Country = g.Key,
            //             Count = g.Count(),
            //             Total = g.Sum(x => x.TotalOrderValue)
            //         };
            //foreach (var g in q9)
            //Console.WriteLine($"{g.Country} - {g.Count} - {g.Total}");
            #endregion
            
            #region Q10
            //Console.WriteLine("\n10. Total Stock:");
            //Console.WriteLine(products.Sum(p => p.UnitsInStock));
            #endregion
            
            #region Q11
            //Console.WriteLine("\n11. Min & Max Price:");
            //Console.WriteLine(products.Min(p => p.UnitPrice));
            //Console.WriteLine(products.Max(p => p.UnitPrice));
            #endregion
            
            #region Q12
            //Console.WriteLine("\n12. Distinct Categories:");
            //foreach (var c in products.Select(p => p.Category).Distinct())
            //Console.WriteLine(c);
            #endregion
            
            #region Q13
            //Console.WriteLine("\n13. setA - setB:");
            //int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            //int[] setB = { 3, 6, 9, 12, 15, 13 };
            //foreach (var x in setA.Except(setB))
            // Console.WriteLine(x);
            #endregion
            
            #region Q14
            //Console.WriteLine("\n14. Countries Diff:");
            //string[] list1 = { "Germany", "France", "UK", "Spain" };
            //string[] list2 = { "france", "SPAIN", "Italy" };
            //foreach (var c in list1.Except(list2, StringComparer.OrdinalIgnoreCase))
            //    Console.WriteLine(c);
            #endregion
            
            #region Q15
            //Console.WriteLine("\n15. Dictionary ID=18:");
            //var dict = products.ToDictionary(p => p.ProductID);
            //Console.WriteLine(dict[18].ProductName);
            #endregion
            
            #region Q16
            //Console.WriteLine("\n16. First >50:");
            //Console.WriteLine(products.First(p => p.UnitPrice > 50).ProductName);
            #endregion
            
            #region Q17
            //Console.WriteLine("\n17. First >500 (safe):");
            //var p17 = products.FirstOrDefault(p => p.UnitPrice > 500);
            //Console.WriteLine(p17?.ProductName ?? "Not Found");
            #endregion
            
            #region Q18
            //Console.WriteLine("\n18. Table 7:");
            //foreach (var x in Enumerable.Range(1, 10))
            //Console.WriteLine($"7 x {x} = {7 * x}");
            #endregion
            
            #region Q19
            //Console.WriteLine("\n19. Even Numbers:");
            //foreach (var x in Enumerable.Range(1, 30).Where(x => x % 2 == 0))
            //Console.WriteLine(x);
            #endregion
            
            #region Q20
           // Console.WriteLine("\n20. Concat:");
           // var q20 = products.Take(3).Select(p => p.ProductName)
           //.Concat(customers.Take(3).Select(c => c.CustomerName));
           // foreach (var x in q20) Console.WriteLine(x);
            #endregion
            
            #region Q21
            //Console.WriteLine("\n21. Pair:");
            //var q21 = products.Zip(customers,
            //    (p, c) => $"{p.ProductName} - {c.CustomerName}");
            //foreach (var x in q21) Console.WriteLine(x);
           #endregion
        }
    }
}
