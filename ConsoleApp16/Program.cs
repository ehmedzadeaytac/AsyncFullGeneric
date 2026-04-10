using ConsoleApp16.Data;
using ConsoleApp16.DataAccess.Concrete_EF;
using ConsoleApp16.Services.Concrete;

namespace ConsoleApp16
{
    internal class Program
    {
        static async void Start()
        {
            using (var context = new StepDBContext())
            {
                //var productDal = new EFProductDal(context);
                //var productService = new ProductService(productDal);

                //var newEntity = new Product
                //{
                //    Name = "Asus Zenbook DUO",
                //    Description = "Ela chox monitorlu laptop",
                //    Price = 4200,
                //    Quantity = 20
                //};

                //await productService.AddAsync(newEntity);

                //var products = await productService.GetListAsync();
                //foreach (var p in products)
                //{
                //    Console.WriteLine($"ID : {p.Id}");
                //    Console.WriteLine($"Name : {p.Name}");
                //    Console.WriteLine($"Description : {p.Describtion}");
                //    Console.WriteLine($"Price : {p.Price}$");
                //    Console.WriteLine($"Quantity : {p.Quantity}");
                //    Console.WriteLine();
                //}
                var categoryDal = new EFCategoryDal(context);
                var categoryService = new CategoryService(categoryDal);


            }
        }

        static void Main(string[] args)
        {
            Start();
            Console.ReadLine();
        }
    }
}
