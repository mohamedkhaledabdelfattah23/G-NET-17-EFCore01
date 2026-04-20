using G_NET_17_EFCore01.Models;
using G_NET_17_EFCore01.Data;
namespace G_NET_17_EFCore01
{
    internal class Program
    {
        static void Main(string[] args)
        {
           using (var context = new BookAtoreDbContext())
            {
                Console.WriteLine("Database Created Successfully ");
                var author = new Author
                {
                    FirstName = "Mohamed",
                    LastName = "Khaled",
                    Email = "Mohamed@gmail.com",
                    Biography = "Writer",
                    DateOfBirth = new DateTime(2000, 5, 13)



                };
                context.Authors.Add(author);
                context.SaveChanges();
            }
        }
    }
}
