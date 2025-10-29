namespace Encapsulation;
using System.Text.RegularExpressions;
public class User
{

    private static int count;
    public int id;

    public string FullName { get; set; }
    public string Email { get; set; }
    private string _password { get;set; }
    public int Age { get; set; }

    public User(string fullName, string email, string password,int age)
    {
        FullName = fullName;
        Email = email;
        Age = age;
        Password = password;
        id = ++count;
    }
    public string Password
    {
        get => _password;
        set
        {
            if (PasswordChecker(value))
            {
                _password = value;
            }
           
           
        }
    }
    

    public static bool PasswordChecker(string password)
    {
        if (password.Length < 8)
        {
            return false;
        }

        if (!Regex.IsMatch(password, @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,}$"))
        {
            return false;
        }
        else
        {
            return true;
        }


    }

    public void printAll()
    {
        Console.WriteLine($"Id: {id}\nFullName: {FullName}\nEmail: {Email} \n Yas:{Age}" );

    }
}



