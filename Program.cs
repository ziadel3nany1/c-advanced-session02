namespace c_advanced_session02
{
    class Program
    {
        static List<Product> SearchProducts(List<Product> products,Func<Product,bool> filter)
        {
            List<Product> result = new List<Product>();
            foreach (Product product in products)
            {
                if (filter(product))
                {
                    result.Add(product);
                }
            }
            return result;
        }

        static void PrintReport(List<Product> products , Action<Product> print)
        {
            foreach (Product product in products)
            {
                print(product);
            }
        }
        static List<string> TransformProducts(List<Product> products, Func<Product, string> func)
        {
            List<string> result = new List<string>();
            foreach (Product product in products)
            {
                result.Add(func(product));
            }
            return result;
        }
        static List<Product> FilterProducts(List<Product> products , Predicate<Product> condition)
        {
            List<Product> result = new List<Product> ();
            foreach (Product product in products)
            {
                if (condition(product))
                {
                    result.Add(product);
                }
            }
            return result;
        }
        static void Main()
        {
            List<Product> catalog = new()
            {
                new Product { Id =1,Name = "Laptop",Category = "Electronics",Price = 1200,Stock = 10 },
                new Product { Id =2,Name = "Phone",Category = "Electronics",Price = 800,Stock = 25 },
                new Product { Id =3,Name = "T-Shirt",Category = "Clothing",Price = 30,Stock = 100 },
                new Product { Id =4,Name = "Jeans",Category = "Clothing",Price = 60,Stock = 50 },
                new Product { Id =5,Name = "Chocolate",Category = "Food",Price = 5,Stock = 200 },
                new Product { Id =6,Name = "Coffee Beans",Category = "Food",Price = 15,Stock = 80 },
                new Product { Id =7,Name = "C# Book",Category = "Books",Price = 45,Stock = 30 },
                new Product { Id =8,Name = "Novel",Category = "Books",Price = 20,Stock = 60 },
                new Product { Id =9,Name = "Headphones",Category = "Electronics",Price = 150,Stock = 40 },
                new Product { Id =10,Name = "Jacket",Category = "Clothing",Price = 120,Stock = 15 }
            };
            #region Task 01 : Smart Product Search
            Console.WriteLine("---Electronics---");
            List<Product> electronics = SearchProducts(
                catalog,x => x.Category == "Electronics"
            );
            foreach (Product x in electronics)
            {
                Console.WriteLine($"{x.Name} - {x.Price}$ - (Stock : {x.Stock})");
            }
            Console.WriteLine("\n---Under 50#---");
            List<Product> cheep = SearchProducts(
                catalog,x => x.Price < 50
            );
            foreach (Product x in cheep)
            {
                Console.WriteLine($"{x.Name} - {x.Price}$ - (Stock : {x.Stock})");
            }

            Console.WriteLine("\n---In Stock---");
            List<Product> inStock = SearchProducts(
                catalog, x => x.Stock > 0
            );
            foreach (Product x in inStock)
            {
                Console.WriteLine($"{x.Name} - {x.Price}$ - (Stock : {x.Stock})");
            }

            Console.WriteLine("\n---Clothing Under 100$---");
            List<Product> clothing = SearchProducts(
                catalog, x => x.Category == "Clothing" && x.Price < 100
            );
            foreach (Product x in clothing)
            {
                Console.WriteLine($"{x.Name} - {x.Price}# - (Stock : {x.Stock})");
            }
            #endregion

            #region Task 03 : Custom Report Generator
            Console.WriteLine("\n---Short Report---");
            PrintReport(catalog, x => {
                Console.WriteLine($"{x.Name} - {x.Price}$");
            });

            Console.WriteLine("\n---Detailed Report---");
            PrintReport(catalog, x => {
                Console.WriteLine($"[{x.Category}] {x.Name} | Price : {x.Price} $ | Stock : {x.Stock}");
            });

            Console.WriteLine("\n---Summary List---");
            List<string> summaryList = TransformProducts(catalog, x => $"{x.Name} ({x.Price}$)");
            foreach(string str in summaryList)
            {
                Console.WriteLine(str);
            }

            Console.WriteLine("\n---Price Lable---");
            List<string> priceLables = TransformProducts(catalog, x => x.Name + " : " + (x.Price > 100 ? "Expensive" : "Affordable"));
            foreach (string str in summaryList)
            {
                Console.WriteLine(str);
            }

            Console.WriteLine("\n---Low-Stock Alert---");

            List<Product> lowStock = FilterProducts(
                catalog, p => p.Stock < 20);

            foreach (Product p in lowStock)
            {
                Console.WriteLine(
                    $"[LOW STOCK] {p.Name}: only {p.Stock} left!");
            }
            #endregion

        }
    }
}