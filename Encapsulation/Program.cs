using System;
using Encapsulation;

class Program
{
    static void Main()
    {
        User[] users = new User[3];
        for (int i = 0; i < users.Length; i++)
        {
            Console.WriteLine("Ad daxil et");
           string fullName=Console.ReadLine();
           Console.WriteLine("Email daxil et");
           string email=Console.ReadLine();
           Console.WriteLine("yas daxil et");
           int age=int.Parse(Console.ReadLine());
           Console.WriteLine("Password daxil et");
           string password = "";
           
           while (true)
           {
                password=Console.ReadLine();
               if (User.PasswordChecker(password))
               {
                   Console.WriteLine("User bitdi");
                   break;
                   
               }
               else
               {
                   Console.WriteLine("Sifre yanlisdir yeniden daxil et ");
               }
               
           }
          users[i]= new User(fullName,email,password,age);  
        }
        Console.WriteLine($"1. Show all users \n 2. Get info by id\n0. Quit");
        while (true)
        {
          byte result = byte.Parse(Console.ReadLine());
          if (result == 0)
          {
              break;
          }
          else if (result == 1)
          {

              foreach (var user in users)
              {
                  user.printAll();
              }

          
          }
          else if (result == 2)
          {
              int inputId=int.Parse(Console.ReadLine());
              foreach (var user in users)
              {
                  if (user.id == inputId)
                  {
                      user.printAll();
                  }
              }
          }
          else
          {
              Console.WriteLine("Bele id yoxdur yeniden yaz");
          }
        
            

        }
    }
}