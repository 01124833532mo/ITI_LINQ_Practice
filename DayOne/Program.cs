namespace DayOne
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //      Use ListGenerators.cs & Customers.xml

            //    var customers = ListGenerators.CustomerList;


            var path = Path.Combine(AppContext.BaseDirectory, "dictionary_english.txt");
            var lines = File.ReadAllLines(path);

            #region LINQ - Restriction Operators
            ////1.Find all products that are out of stock.
            //var outOfStockProducts = ListGenerators.ProductList.Where(p => p.UnitsInStock == 0).ToList();

            //foreach (var product in outOfStockProducts)
            //{
            //    Console.WriteLine($"Out of Stock: {product.ProductName}");
            //}

            ////2.Find all products that are in stock and cost more than 3.00 per unit.
            //var expensiveInStockProducts = ListGenerators.ProductList.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3.00m).ToList();

            //foreach (var product in expensiveInStockProducts)
            //{
            //    Console.WriteLine($"Expensive In Stock: {product.ProductName} - Price: {product.UnitPrice}");
            //}

            ////3.Returns digits whose name is shorter than their value.

            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //var res = Arr.Where((e, index) => e.Length < index).ToList();
            //foreach (var item in res)
            //{
            //    Console.WriteLine($"Digit with name shorter than value: {item}");
            //} 
            #endregion


            #region LINQ - Element Operators
            ////Use ListGenerators.cs & Customers.xml
            ////1.Get first Product out of Stock
            //var firstOutOfStockProduct = ListGenerators.ProductList.FirstOrDefault(p => p.UnitsInStock == 0);
            //Console.WriteLine($"first out of stock {firstOutOfStockProduct}");

            ////2.Return the first product whose Price > 1000, unless there is no match, in which case null is returned.
            //var res = ListGenerators.ProductList.FirstOrDefault(p => p.UnitPrice > 1000);
            //Console.WriteLine($"first product whose price > 1000: {res}");

            ////3.Retrieve the second number greater than 5
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var seres = Arr.Where(n => n > 5).Skip(1).FirstOrDefault();
            //Console.WriteLine($"seconde num is {seres}");

            #endregion

            #region LINQ - Set Operators
            ////Use ListGenerators.cs & Customers.xml

            ////1.Find the unique Category names from Product List
            //var uniqueCategories = ListGenerators.ProductList.Select(p => p.Category).Distinct().ToList();

            //foreach (var category in uniqueCategories)
            //{
            //    Console.WriteLine($"Unique Category: {category}");
            //}
            ////2.Produce a Sequence containing the unique first letter from both product and customer names.
            //var uniqueFirstLetters = ListGenerators.ProductList.Select(p => p.ProductName[0])
            //    .Union(ListGenerators.CustomerList.Select(c => c.CompanyName[0]))
            //    .Distinct()
            //    .ToList();


            ////3.Create one sequence that contains the common first letter from both product and customer names.
            //var res = ListGenerators.ProductList.Select(p => p.ProductName[0])
            //    .Intersect(ListGenerators.CustomerList.Select(c => c.CompanyName[0])).ToList();

            //foreach (var p in res)
            //    Console.WriteLine(p);


            ////4.Create one sequence that contains the first letters of product names that are not also first letters of customer names.

            //var res2 = ListGenerators.ProductList.Select(p => p.ProductName[0])
            //    .Except(ListGenerators.CustomerList.Select(c => c.CompanyName[0])).ToList();
            //foreach (var p in res2)
            //    Console.WriteLine(p);


            ////5.Create one sequence that contains the last Three Characters in each names of all customers and products, including any duplicates

            //var res3 = ListGenerators.ProductList.Select(p => p.ProductName.Length >= 3 ? p.ProductName.Substring(p.ProductName.Length - 3) : p.ProductName)
            //    .Union(ListGenerators.CustomerList.Select(c => c.CompanyName.Length >= 3 ? c.CompanyName.Substring(c.CompanyName.Length - 3) : c.CompanyName))
            //    .ToList();

            //foreach (var item in res3)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion

            #region LINQ - Aggregate Operators
            //1.Uses Count to get the number of odd numbers in the array

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var countOfOddNumbers = Arr.Count(n => n % 2 != 0);
            //Console.WriteLine($"Count of odd numbers is {countOfOddNumbers}");


            ////2.Return a list of customers and how many orders each has.
            //var customerOrderCounts = ListGenerators.CustomerList.Select(c => new
            //{
            //    CustomerName = c.CompanyName,
            //    OrderCount = c.Orders.Count()
            //}).ToList();

            //foreach (var customer in customerOrderCounts)
            //{
            //    Console.WriteLine($"Customer: {customer.CustomerName}, Order Count: {customer.OrderCount}");
            //}



            ////3.Return a list of categories and how many products each has
            //var categoryProductCounts = ListGenerators.ProductList.GroupBy(p => p.Category)
            //    .Select(g => new
            //    {
            //        Category = g.Key,
            //        ProductCount = g.Count()
            //    }).ToList();

            ////4.Get the total of the numbers in an array.
            //int[] Arr2 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var total = Arr2.Sum();
            //Console.WriteLine($" {total}");




            //5.Get the total number of characters of all words in dictionary_english.txt(Read dictionary_english.txt into Array of String First).

            //var totalCharacters = lines.Sum(line => line.Length);

            //Console.WriteLine(totalCharacters);


            ////6.Get the total units in stock for each product category.
            //var totalUnitsInStockByCategory = ListGenerators.ProductList.GroupBy(p => p.Category)
            //    .Select(g => new
            //    {
            //        Category = g.Key,
            //        TotalUnitsInStock = g.Sum(p => p.UnitsInStock)
            //    }).ToList();

            //foreach (var category in totalUnitsInStockByCategory)
            //{
            //    Console.WriteLine($"Category {category.Category}, Total Units In Stock {category.TotalUnitsInStock}");
            //}


            ////7.Get the length of the shortest word in dictionary_english.txt(Read dictionary_english.txt into Array of String First).

            //var shortestWordLength = lines.MinBy(line => line.Length);
            //Console.WriteLine($"Shortest word is {shortestWordLength}");


            ////8.Get the cheapest price among each category's products
            //var res = ListGenerators.ProductList.GroupBy(p => p.Category).Select(g => new
            //{
            //    Category = g.Key,
            //    cheapestprice = g.MinBy(p => p.UnitPrice)
            //});

            //foreach (var item in res)
            //{
            //    Console.WriteLine($"Category: {item.Category}, Cheapest Product: {item.cheapestprice.ProductName}, Price: {item.cheapestprice.UnitPrice}");
            //}

            ////10.Get the length of the longest word in dictionary_english.txt(Read dictionary_english.txt into Array of String First).

            //var longestWordLength = lines.MaxBy(line => line.Length);
            //Console.WriteLine($"Longest word is {longestWordLength}");


            ////11.Get the most expensive price among each category's products.

            //var res2 = ListGenerators.ProductList.GroupBy(p => p.Category).Select(g => new
            //{
            //    Category = g.Key,
            //    mostExpensivePrice = g.MaxBy(p => p.UnitPrice)
            //});

            //foreach (var item in res2)
            //{
            //    Console.WriteLine($"Category: {item.Category}, Most Expensive Product: {item.mostExpensivePrice.ProductName}, Price: {item.mostExpensivePrice.UnitPrice}");
            //}

            ////12.Get the products with the most expensive price in each category.

            //    var res3 = ListGenerators.ProductList.GroupBy(p => p.Category).Select(g => new
            //    {
            //        Category = g.Key,
            //        mostExpensivePrice = g.Where(p => p.UnitPrice == g.Max(p => p.UnitPrice)).ToList()
            //        });

            //foreach (var item in res3)
            //    {

            //    Console.WriteLine($"Category: {item.Category}, Most Expensive Products:");

            //}


            ////13.Get the average length of the words in dictionary_english.txt(Read dictionary_english.txt into Array of String First).

            //var averageWordLength = lines.Average(line => line.Length);
            //Console.WriteLine($"Average word length is {averageWordLength}");

            ////14.Get the average price of each category's products.
            //var res4 = ListGenerators.ProductList.GroupBy(p => p.Category).Select(g => new
            //{
            //    Category = g.Key,
            //    averagePrice = g.Average(p => p.UnitPrice)
            //}); 
            #endregion

            #region LINQ - Ordering Operators
            //1.Sort a list of products by name
            //var sortedProductsByName = ListGenerators.ProductList.OrderBy(p => p.ProductName).ToList();

            //foreach (var product in sortedProductsByName) { 

            //    Console.WriteLine($"Product Name: {product.ProductName}");
            //}

            ////2.Uses a custom comparer to do a case -insensitive sort of the words in an array.
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var result = Arr.OrderBy(word => word, new CustomComparare()).ToList();

            ////3.Sort a list of products by units in stock from highest to lowest.

            //    var res = ListGenerators.ProductList.OrderByDescending(p => p.UnitsInStock).ToList();

            //foreach (var product in res)
            //{
            //    Console.WriteLine($"Product Name: {product.ProductName}, Units In Stock: {product.UnitsInStock}");
            //}

            ////4.Sort a list of digits, first by length of their name, and then alphabetically by the name itself.

            //string[] Arr2 = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var sortedDigits = Arr2.OrderBy(digit => digit.Length).ThenBy(digit => digit).ToList();

            //foreach (var digit in sortedDigits)
            //{
            //    Console.WriteLine(digit);
            //}

            ////5.Sort first by word length and then by a case -insensitive sort of the words in an array.

            //string[] words = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var sortedWords = words.OrderBy(word => word.Length).ThenBy(word => word, new CustomComparare()).ToList();


            ////6.Sort a list of products, first by category, and then by unit price, from highest to lowest.

            //var sortedProducts = ListGenerators.ProductList
            //    .OrderBy(p => p.Category)
            //    .ThenByDescending(p => p.UnitPrice)
            //    .ToList();

            //foreach (var product in sortedProducts)
            //{
            //    Console.WriteLine($"Category: {product.Category}, Product Name: {product.ProductName}, Unit Price: {product.UnitPrice}");

            //}

            ////7.Sort first by word length and then by a case -insensitive descending sort of the words in an array.

            //string[] Arr3 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var sortedWordsDescending = Arr3.OrderBy(word => word.Length).ThenByDescending(word => word, new CustomComparare()).ToList();
            //foreach (var word in sortedWordsDescending)
            //{
            //    Console.WriteLine(word);

            //}


            //8.Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.

            //string[] Arr4 = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //var result2 = Arr4.Where(d => d[1] == 'i').Reverse().ToList();
            //foreach (var digit in result2)
            //{
            //    Console.WriteLine(digit);
            //} 
            #endregion

            #region LINQ - Partitioning Operators
            ////Get the first 3 orders from customers in Washington
            //    var ordersFromWashington = ListGenerators.CustomerList
            //        .Where(c => c.Region == "WA")
            //        .SelectMany(c => c.Orders)
            //        .Take(3)
            //        .ToList();

            //foreach (var order in ordersFromWashington)
            //{
            //    Console.WriteLine($"Order ID: {order.OrderID}");
            //}

            ////2.Get all but the first 2 orders from customers in Washington.

            //var ordersFromWashingtonSkip = ListGenerators.CustomerList
            //    .Where(c => c.Region == "WA")
            //    .SelectMany(c => c.Orders)
            //    .Skip(2)
            //    .ToList();

            //foreach (var order in ordersFromWashingtonSkip)
            //{
            //     Console.WriteLine($"Order ID: {order.OrderID}");
            //}

            ////3.Return elements starting from the beginning of the array until a number is hit that is less than its position in the array.
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result3 = numbers.TakeWhile((n, index) => n >= index).ToList();
            //foreach (var number in result3)
            //{
            //    Console.WriteLine(number);
            //}

            ////4.Get the elements of the array starting from the first element divisible by 3.
            //var result4 = numbers.SkipWhile(n => n % 3 != 0).ToList();
            //foreach (var number in result4)
            //{
            //    Console.WriteLine(number);
            //}
            ////5.Get the elements of the array starting from the first element less than its position.

            //var result5 = numbers.SkipWhile((n, index) => n >= index).ToList();

            //foreach (var number in result5)
            //{
            //    Console.WriteLine(number);

            //}

            #endregion

            //1.Return a sequence of just the names of a list of products.

            #region LINQ - Projection Operators
            //var productNames = ListGenerators.ProductList.Select(p => p.ProductName).ToList();
            //foreach (var name in productNames)
            //{
            //    Console.WriteLine(name);
            //}

            ////2.Produce a sequence of the uppercase and lowercase versions of each word in the original array(Anonymous Types).
            //string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            //var upperAndLower = words.Select(word => new
            //{
            //    Upper = word.ToUpper(),
            //    Lower = word.ToLower()
            //}).ToList();


            ////3.Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type.

            //var res = ListGenerators.ProductList.Select(p => new
            //{
            //    p.ProductName,
            //    p.Category,
            //    Price = p.UnitPrice
            //}).ToList();

            //foreach (var item in res)
            //{
            //    Console.WriteLine($"Product Name: {item.ProductName}, Category: {item.Category}, Price: {item.Price}");
            //}

            ////4.Determine if the value of ints in an array match their position in the array.
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var res2 = Arr.Select((index, el) => index == el).ToList();
            //foreach (var item in res2)
            //{
            //    Console.WriteLine(item);
            //}


            ////5.Returns all pairs of numbers from both arrays such that the number from numbersA is less than the number from numbersB.

            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };

            //var pairs = numbersA.SelectMany(a => numbersB, (a, b) => new { a, b })
            //    .Where(pair => pair.a < pair.b)
            //    .ToList();

            ////6.Select all orders where the order total is less than 500.00.
            //    var res3 = ListGenerators.CustomerList
            //        .SelectMany(c => c.Orders)
            //        .Where(o => o.Total < 500.00m)
            //        .ToList();

            //foreach (var order in res3)
            //{
            //    Console.WriteLine($"Order ID: {order.OrderID}, Total: {order.Total}");

            //}



            ////7.Select all orders where the order was made in 1998 or later.
            //var res4 = ListGenerators.CustomerList
            //    .SelectMany(c => c.Orders)
            //    .Where(o => o.OrderDate.Year >= 1998)
            //    .ToList();
            //foreach (var order in res4)
            //{
            //    Console.WriteLine($"Order ID: {order.OrderID}, Order Date: {order.OrderDate}");
            //}



            #endregion

            #region LINQ - Quantifiers
            ////1.Determine if any of the words in dictionary_english.txt(Read dictionary_english.txt into Array of String First) contain the substring 'ei'.

            //var containsEi = lines.Any(line => line.Contains("ei"));
            //Console.WriteLine($"Any word contains 'ei': {containsEi}");

            ////2.Return a grouped a list of products only for categories that have at least one product that is out of stock.
            //var res = ListGenerators.ProductList
            //    .Where(p => p.UnitsInStock == 0)
            //    .GroupBy(p => p.Category)
            //    .ToList();

            //    foreach (var group in res)
            //    {
            //        Console.WriteLine($"Category: {group.Key}");
            //        foreach (var product in group)
            //        {

            //            Console.WriteLine($"  Product Name: {product.ProductName}, Units In Stock: {product.UnitsInStock}");
            //        }
            //    }

            ////3.Return a grouped a list of products only for categories that have all of their products in stock.

            //    var res2 = ListGenerators.ProductList
            //    .GroupBy(p => p.Category)
            //    .Where(g => g.All(p => p.UnitsInStock > 0))
            //    .ToList();

            //foreach (var group in res2)
            //{
            //    Console.WriteLine($"Category: {group.Key}");
            //    foreach (var product in group)
            //    {
            //        Console.WriteLine($"  Product Name: {product.ProductName}, Units In Stock: {product.UnitsInStock}");
            //    }
            //}


            #endregion

            #region   LINQ - Grouping Operators


            //1.Use group by to partition a list of numbers by their remainder when divided by 5
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var res = numbers.GroupBy(n => n % 5).ToList();
            //foreach (var group in res)
            //{
            //    Console.WriteLine($"Numbers with remainder {group.Key} when divided by 5:");
            //    foreach (var number in group)
            //    {
            //        Console.WriteLine(number);
            //    }
            //}
            ////            2.Uses group by to partition a list of words by their first letter.
            ////Use dictionary_english.txt for Input



            //var res2 = lines.GroupBy(line => line[0]).ToList();
            //foreach (var group in res2)
            //{
            //    Console.WriteLine($"Words starting with '{group.Key}':");
            //    foreach (var word in group)
            //    {
            //        Console.WriteLine(word);

            //    }
            //}


            //string[] Arr = { "from   ", " salt", " earn ", "  last   ", " near ", " form  " };
            //var res3 = Arr.GroupBy(word => word.Trim().ToLower(), new AnagramComparer()).ToList();
            //foreach (var group in res3)
            //{
            //    Console.WriteLine($"Anagram Group: {group.Key}");
            //    foreach (var word in group)
            //    {
            //        Console.WriteLine(word);
            //    }
            //}

            #endregion








        }
    }
}
