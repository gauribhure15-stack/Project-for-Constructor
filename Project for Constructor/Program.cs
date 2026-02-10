//Q1.Default Constructor
//Create a class AdminUser with properties AdminId, Name, and IsActive.
//The default constructor should set IsActive = true.
//Create an object and print the IsActive value.

//using System;

//public class AdminUser
//{
//    public int AdminId { get; set; }
//    public string Name { get; set; }
//    public bool IsActive { get; set; }

//    // Default Constructor
//    public AdminUser()
//    {
//        IsActive = true;
//    }
//}

//public class Program
//{
//   public static void Main(string[]args)
//    {
//        AdminUser admin = new AdminUser();
//        Console.WriteLine("IsActive: " + admin.IsActive);
//    }
//}

//Q2. Parameterized Constructor
//Create a class LoginSession with AdminId and LoginTime.
//Initialize values using parameterized constructor and print login details.
//PART 2: OVERLOADING & this KEYWORD

//using System;

//public class LoginSession
//{
//    public int AdminId { get; set; }
//    public DateTime LoginTime { get; set; }

//    // Parameterized Constructor
//    public LoginSession(int adminId, DateTime loginTime)
//    {
//        AdminId = adminId;
//        LoginTime = loginTime;
//    }
//}

//class Program
//{
//   public static void Main()
//    {
//        LoginSession session = new LoginSession(101, DateTime.Now);
//        Console.WriteLine($"AdminId: {session.AdminId}, LoginTime: {session.LoginTime}");
//    }
//}

//Q3.Constructor Overloading
//Create a class UserProfile with Name, Age, and City.
//Create three constructors:
//1.Name only
//2. Name and Age
//3. Name, Age, and City
//Create objects using all constructors and print details.

//using System;

//public class Profile
//{
//    public string Name;
//    public int Age;
//    public string City;

//    
//    public Profile(string name)
//    {
//        Name = name;
//    }

//    
//    public Profile(string name, int age)
//    {
//        Name = name;
//        Age = age;
//    }

//    
//    public Profile(string name, int age, string city)
//    {
//        Name = name;
//        Age = age;
//        City = city;
//    }

//    public void Display()
//    {
//        Console.WriteLine($"Name: {Name}, Age: {Age}, City: {City}");
//    }
//}

//class Program
//{
//   public static void Main(string[]args)
//    {
//        Profile u1 = new Profile("Gauri");
//        Profile u2 = new Profile("Snehal", 23);
//        Profile u3 = new Profile("Rutuja", 24, "Pune");


//        u1.Display();
//        u2.Display();
//        u3.Display();
//    }
//}

//Q4.Constructor Chaining using this
//Modify UserProfile constructors so that:-Second constructor calls first using this - Third constructor calls second using this
//Avoid duplicate code

//using System;

//public class UserProfile
//{
//    public string Name;
//    public int Age;
//    public string City;


//    public UserProfile(string name)
//    {
//        Name = name;
//        Age = 0;
//        City = "Not specified";
//    }


//    public UserProfile(string name, int age) : this(name)
//    {
//        Age = age;
//    }


//    public UserProfile(string name, int age, string city) : this(name, age)
//    {
//        City = city;
//    }

//    public void Display()
//    {
//        Console.WriteLine($"Name: {Name}, Age: {Age}, City: {City}");
//    }
//}

//class Program
//{
//   public static void Main(string[]args)
//    {
//        UserProfile u1 = new UserProfile("Gauri");
//        UserProfile u2 = new UserProfile("Snehal", 23);
//        UserProfile u3 = new UserProfile("Rutuja", 24, "Pune");

//        u1.Display();
//        u2.Display();
//        u3.Display();
//    }
//}

//Q5.Constructor Chaining using base
//Create a base class Admin with constructor accepting Name.
//Create derived class SuperAdmin with constructor accepting Name and PermissionLevel.
//Use base keyword to call parent constructor and print details.

//using System;

//public class Admin
//{
//    public string Name;


//    public Admin(string name)
//    {
//        Name = name;
//    }
//}

//class SuperAdmin : Admin
//{
//    public string PermissionLevel;


//    public SuperAdmin(string name, string permissionLevel) : base(name)
//    {
//        PermissionLevel = permissionLevel;
//    }

//    public void Display()
//    {
//        Console.WriteLine("Name: " + Name);
//        Console.WriteLine("Permission Level: " + PermissionLevel);
//    }
//}

//class Program
//{
//   public static void Main(string[]args)
//    {
//        SuperAdmin sa = new SuperAdmin("Gauri", "Full Access");
//        sa.Display();
//    }
//}



//Q6.Private Constructor
//Create a class AdminConfig with a private constructor and a static property AppName.
//Explain why private constructor is used and mention real - time use case.

//public class AdminConfig
//{

//    public static string AppName { get; set; } = "MyApplication";


//    private AdminConfig()
//    {
//    }
//}

//Create a class AppSettings with: -Static constructor initializing ApplicationName - Normal constructor initializing Environment
//Print both values and explain execution order

using System;

public class AppSettings
{
    public static string ApplicationName;
    public string Environment;

    
    static AppSettings()
    {
        ApplicationName = "Admin Portal";
        Console.WriteLine("Static constructor executed");
    }

    
    public AppSettings(string environment)
    {
        Environment = environment;
        Console.WriteLine("Normal constructor executed");
    }
}

class Program
{
   public static void Main(string[]args)
    {
        AppSettings app = new AppSettings("Production");

        Console.WriteLine($"Application Name: {AppSettings.ApplicationName}");
        Console.WriteLine($"Environment: {app.Environment}");
    }
}
