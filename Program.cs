namespace C__Advanced_Session02
{
    internal class Program
    {
        public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
        {
            List<Product> result = new List<Product>();


            foreach (var product in products)
            {
                if (filter(product))
                { result.Add(product); }


            }
            return result;




        }
        public static void PrintReport(List<Product> products, Action<Product> filter)
        {
            foreach (Product product in products)
                filter.Invoke(product);

        }

        public static List<string> TransformProducts(List<Product> products, Func<Product, string> trans)
        {
            List<string> result = new List<string>();
            foreach (Product product in products)
            {
                result.Add(trans.Invoke(product));

            }
            return result;

        }

        public static List<Product> FilterProducts(List<Product> products, Predicate<Product> filter)
        {
            List<Product> res = new List<Product>();

            foreach (Product product in products)
            {
                res.Add(product);
            }
            return res;

        }
        static void Main(string[] args)
        {



            List<Product> catalog = new()
            {//Electronics,Clothing,Food,Books
            new Product{Id=1,Name="Laptop",Category="Electronics",Price=1200,Stock=10},
            new Product{Id=2,Name="Phone",Category="Electronics",Price=800,Stock=25},
            new Product{Id=3,Name="T-Shirt",Category="Clothing",Price=30,Stock=100},
            new Product{Id=4,Name="Jeans",Category="Clothing",Price=60,Stock=50},
            new Product{Id=5,Name="Chocolate",Category="Food",Price=5,Stock=200},
            new Product{Id=6,Name="Coffee Beans",Category="Food",Price=15,Stock=80},
            new Product{Id=7,Name="C# Book",Category="Books",Price=45,Stock=30},
            new Product{Id=8,Name="Novel",Category="Books",Price=20,Stock=60},
            new Product{Id=9,Name="Headphones",Category="Electronics",Price=150,Stock=40},
            new Product{Id=10,Name="Jacket",Category="Clothing",Price=120,Stock=15},
            };

            // 1. All Electronics products
            List<Product> electronics = SearchProducts(catalog, p => p.Category == "Electronics");
            Console.WriteLine("       --Electronics--\n\n");
            foreach (Product product in electronics)
            { Console.WriteLine($"{product.Name}  - ${product.Price} (Stock : {product.Stock})"); }
            // 2.Products cheaper than $50

            List<Product> L50 = SearchProducts(catalog, p => p.Price < 50);
            Console.WriteLine("\n         --Under50--\n\n");
            foreach (Product product in L50)
            { Console.WriteLine($"{product.Name}  - ${product.Price} (Stock : {product.Stock})"); }

            //3.Products that are in stock(Stock > 0)
            List<Product> stockL0 = SearchProducts(catalog, p => p.Stock > 0);
            Console.WriteLine("\n         --inStock--\n\n");
            foreach (Product product in stockL0)
            { Console.WriteLine($"{product.Name}  - ${product.Price} (Stock : {product.Stock})"); }
            //4.Clothing products under $100
            List<Product> U100 = SearchProducts(catalog, p => p.Price < 100 && p.Category == "Clothing");
            Console.WriteLine("\n         --ClothingUnder100--\n\n");
            foreach (Product product in U100)
            { Console.WriteLine($"{product.Name}  - ${product.Price} (Stock : {product.Stock})"); }


            Console.WriteLine("----------------------------------------");
            Console.WriteLine("\n     ---Short Reprot---\n");
            PrintReport(catalog, a => Console.WriteLine($"{a.Name} -${a.Price}"));

            Console.WriteLine("\n     ---Detailed Report---\n");
            PrintReport(catalog, a => Console.WriteLine($"[{a.Category}] {a.Name} | Price: ${a.Price} | Stock:{a.Stock}"));
            Console.WriteLine("===================================================");
            List<string> summary = TransformProducts(catalog, t => $"{t.Name}  ${t.Price}");
            foreach (string s in summary)
            {

                Console.WriteLine(s);
            }
            Console.WriteLine("====================================================");
            List<string> Label = TransformProducts(catalog, l => l.Price > 100 ? $"{l.Name} :Expensive!" : $"{l.Name} :Affordable");


            foreach (string l in Label) { Console.WriteLine(l); }


            Console.WriteLine("====================================================");

            //  مش عارف اعمل check ف lambda exp فعملته جوه ال loop
            List<Product> Alert = FilterProducts(catalog, A => A.Stock < 20);
            foreach (Product p in Alert)
            {

                if (p.Stock < 20)
                    Console.WriteLine($"[LOW STOCK] {p.Name}Only {p.Stock} Left");
            }
        }
    }
}


