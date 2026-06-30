namespace c_dav8._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Product product = new Product();
            product.Id = 0;
            product.Name = "rame";
            product.Price = 50;
            product.Nuts = true;
            product.Image = "link";
            product.Vegeterian = true;
            product.Spiciness = 0;
            product.Category = "Soups";


            Product product2 = new Product();
            product2.Id = 0;
            product2.Name = "rame2";
            product2.Price = 500;
            product2.Nuts = true;
            product2.Image = "link2";
            product2.Vegeterian = true;
            product2.Spiciness = 0;
            product2.Category = "Soups2";


            Product[] products = [product, product2];

            foreach (var item in products)
            {
                item.Printinfo();
                Console.WriteLine(item.IsVegeterianAndNuts());
            }
        }
    }
}
