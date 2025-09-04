namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            //TestUserDbContext db = new TestUserDbContext();
            ////.....
            //db.Dispose();

            ///CRUD

            using (TestUserDbContext db = new TestUserDbContext())
            {

                ///INSERT

                //1.0 створення двох об'єктів User
                //User user1 = new User { Name = "Tom", Email = "33@gmail.com" };
                //User user2 = new User { Name = "Alice", Email = "40@gmail.com" };

                //////// додавання їх у бд
                //db.Users.Add(user1);
                //db.Users.Add(user2);
                //db.SaveChanges();
                //Console.WriteLine("Об'єкти успішно збережені");

                //1.1

                // List<User> us = new List<User>()
                //  {
                //      new User(){Name="Oleg",Email="oleg@gmail.com"},
                //      new User(){Name="Olga",Email="olga@gmail.com"}
                //  };

                //// db.Users.AddRangeAsync(us);

                // db.Users.AddRange(us);
                // db.SaveChanges();

                //////////////////////////////////////////////////


                ////SELECT
               
                // отримання об'єктів з бд та виведення на консоль
                //var users = db.Users.ToList();
                //Console.WriteLine("Список об'єктів:");
                //foreach (User u in users)
                //{
                //    Console.WriteLine($"{u.Id}.{u.Name} - {u.Email}");
                //}


                ///редагування 
                ///
                ////UPDATE

                //User us = db.Users.FirstOrDefault();
                //if (us != null)
                //{
                //    us.Name = us.Name + "_new";
                //}
                //db.SaveChanges();



                ////// видалення 
                ///
                /// DELETE
                
                User us1 = db.Users.FirstOrDefault();
                if (us1 != null)
                {
                    db.Users.Remove(us1);
                }
                db.SaveChanges();




            }

            Console.ReadLine();
    
        }    
    }
}
