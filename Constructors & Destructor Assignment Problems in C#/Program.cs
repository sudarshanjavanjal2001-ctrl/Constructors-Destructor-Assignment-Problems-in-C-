//Constructors & Destructor Assignment Problems in C#
//◆ Basic Constructor Problems

//Q1. Create a student class with a default constructor that sets default values for Name, RollNo, and Marks. Display them.
//using System;

//public class Student
//{

//    public string Name { get; set; }
//    public int RollNo { get; set; }
//    public double Marks { get; set; }


//    public Student()
//    {
//        this.Name = "Default Student";
//        this.RollNo = 0;
//        this.Marks = 0.0;
//        Console.WriteLine("[INFO] Default Student object created and initialized.");
//    }


//    public void DisplayDetails()
//    {
//        Console.WriteLine("\n--- Student Details (Default) ---");
//        Console.WriteLine($"Name:    {Name}");
//        Console.WriteLine($"Roll No: {RollNo}");
//        Console.WriteLine($"Marks:   {Marks:F2}");
//        Console.WriteLine(new string('-', 35));
//    }
//}

//public class Program
//{
//    public static void Main(string[] args)
//    {
//        Console.WriteLine("\n--- Q1. Default Constructor Assignment ---");


//        Student student1 = new Student();

//        student1.DisplayDetails();


//    }
//}

////Q2.Create a Car class with a parameterized constructor that initializes Brand, Model, and Year.
//using System;

//public class Car
//{

//    public string Brand { get; set; }
//    public string Model { get; set; }
//    public int Year { get; set; }

//    public Car(string brand, string model, int year)
//    {

//        this.Brand = brand;
//        this.Model = model;
//        this.Year = year;
//        Console.WriteLine($"[INFO] Car object created: {brand} {model} ({year})");
//    }

//    public void DisplayDetails()
//    {
//        Console.WriteLine("\n--- Car Details ---");
//        Console.WriteLine($"Brand: {Brand}");
//        Console.WriteLine($"Model: {Model}");
//        Console.WriteLine($"Year:  {Year}");
//        Console.WriteLine(new string('-', 20));
//    }
//}

//public class Program
//{
//    public static void Main(string[] args)
//    {
//        Console.WriteLine("\n--- Q2. Parameterized Constructor Assignment ---");


//        Car car1 = new Car("Tesla", "Model 3", 2023);


//        Car car2 = new Car("Ford", "Mustang", 1969);


//        car1.DisplayDetails();
//        car2.DisplayDetails();

//    }
//}

////Q3.Create a Rectangle class with a constructor to initialize Length and Width, and a method to calculate Area.
//using System;

//public class Rectangle
//{
//    public double Length { get; set; }
//    public double Width { get; set; }

//    public Rectangle(double length, double width)
//    {

//        if (length <= 0 || width <= 0)
//        {
//            throw new ArgumentException("Length and Width must be positive values.");
//        }
//        this.Length = length;
//        this.Width = width;
//        Console.WriteLine($"[INFO] Rectangle created: {length} x {width}");
//    }


//    public double CalculateArea()
//    {
//        return Length * Width;
//    }
//}

//public class Program
//{
//    public static void Main(string[] args)
//    {
//        Console.WriteLine("\n--- Q3. Parameterized Constructor & Area Method Assignment ---");


//        Rectangle rect1 = new Rectangle(10.5, 5.0);


//        double area = rect1.CalculateArea();


//        Console.WriteLine("\n--- Rectangle Details ---");
//        Console.WriteLine($"Length: {rect1.Length:F2}");
//        Console.WriteLine($"Width:  {rect1.Width:F2}");
//        Console.WriteLine($"Area:   {area:F2}"); // 10.5 * 5.0 = 52.50
//        Console.WriteLine(new string('-', 35));


//    }
//}

//Q4.Create a Book class with constructor overloading:
//Constructor 1: Only Title
//Constructor 2: Title + Author
//Constructor 3: Title + Author + Price
//using System;

//public class Book
//{

//    public string Title { get; set; }
//    public string Author { get; set; }
//    public decimal Price { get; set; }

//    private const string DEFAULT_AUTHOR = "Unknown";
//    private const decimal DEFAULT_PRICE = 0.00m;

//    public Book(string title) : this(title, DEFAULT_AUTHOR, DEFAULT_PRICE)
//    {
//        Console.WriteLine($"[INFO] Constructor 1 called: Only Title ('{title}')");
//    }


//    public Book(string title, string author) : this(title, author, DEFAULT_PRICE)
//    {
//        Console.WriteLine($"[INFO] Constructor 2 called: Title ('{title}') + Author ('{author}')");
//    }

//    public Book(string title, string author, decimal price)
//    {
//        this.Title = title;
//        this.Author = author;
//        this.Price = Math.Max(DEFAULT_PRICE, price); 
//        Console.WriteLine($"[INFO] Constructor 3 (Primary) initialized object: {title}");
//    }

//    public void DisplayInfo()
//    {
//        Console.WriteLine("\n--- Book Details ---");
//        Console.WriteLine($"Title:  {Title}");
//        Console.WriteLine($"Author: {Author}");
//        Console.WriteLine($"Price:  {Price:C}");
//        Console.WriteLine(new string('-', 30));
//    }
//}

//public class Program
//{
//    public static void Main(string[] args)
//    {
//        Console.WriteLine("\n--- Q4. Constructor Overloading Assignment ---");


//        Book book1 = new Book("The Title Only Book");

//        Book book2 = new Book("The Great Adventure", "Jules Verne");


//        Book book3 = new Book("C# Programming", "Microsoft", 59.99m);


//        book1.DisplayInfo();
//        book2.DisplayInfo();
//        book3.DisplayInfo();


//    }
//}

//◆ Intermediate Constructor Problems
//Q5. Create a BankAccount class with fields Account Number, Balance.:Use a constructor to initialize account number and balance.Add methods Deposit () and Withdraw().
//using System;

//public class BankAccount
//{
    
//    public string AccountNumber { get; private set; }
//    public decimal Balance { get; private set; }

    
   
//    public BankAccount(string accountNumber, decimal initialBalance)
//    {
//        this.AccountNumber = accountNumber;
        
//        this.Balance = Math.Max(0.00m, initialBalance);
//        Console.WriteLine($"\n[INFO] Account {accountNumber} created with initial balance: {this.Balance:C}");
//    }

//    public void Deposit(decimal amount)
//    {
//        if (amount > 0)
//        {
//            Balance += amount;
//            Console.WriteLine($"\nDeposit successful. Amount: {amount:C}");
//            Console.WriteLine($"New Balance: {Balance:C}");
//        }
//        else
//        {
//            Console.WriteLine("\n❌ Error: Deposit amount must be positive.");
//        }
//    }

   
//    public bool Withdraw(decimal amount)
//    {
//        if (amount <= 0)
//        {
//            Console.WriteLine("\n❌ Error: Withdrawal amount must be positive.");
//            return false;
//        }

//        if (amount <= Balance)
//        {
//            Balance -= amount;
//            Console.WriteLine($"\nWithdrawal successful. Amount: {amount:C}");
//            Console.WriteLine($"New Balance: {Balance:C}");
//            return true;
//        }
//        else
//        {
//            Console.WriteLine("\n❌ Error: Insufficient funds for withdrawal.");
//            Console.WriteLine($"Current Balance: {Balance:C}, Requested: {amount:C}");
//            return false;
//        }
//    }
//}

//public class Program
//{
//    public static void Main(string[] args)
//    {
//        Console.WriteLine("\n--- Q5. BankAccount Class with Constructor and Methods ---");

       
//        BankAccount myAccount = new BankAccount("987654321", 1000.50m);

       
//        myAccount.Deposit(250.00m);

        
//        myAccount.Withdraw(75.50m);

     
//        myAccount.Withdraw(2000.00m);

//        Console.WriteLine("\nConstructors assignment completed. Press Enter to exit.");
//        Console.ReadLine();
//    }
//}

//Q6.Create a Circle class with readonly Radius set using a constructor, and methods CalculateArea() and CalculateCircumference().
//using System;

//public class Circle
//{
//    // 1. Read-only Property for Radius
//    // 'private set;' ensures the radius can only be set within the class, 
//    // typically in the constructor. 'get;' allows public read access.
//    public double Radius { get; private set; }

//    // Constant for Pi (using Math.PI for high precision)
//    private const double PI = Math.PI;

//    // 2. Parameterized Constructor
//    // This is the ONLY place Radius can be initialized or set.
//    public Circle(double radius)
//    {
//        if (radius <= 0)
//        {
//            throw new ArgumentException("Radius must be a positive value.");
//        }
//        this.Radius = radius;
//        Console.WriteLine($"[INFO] Circle object created with Radius: {radius:F2}");
//    }

//    // 3. Method to calculate the Area (Area = π * r²)
//    public double CalculateArea()
//    {
//        return PI * Radius * Radius;
//    }

//    // 4. Method to calculate the Circumference (Circumference = 2 * π * r)
//    public double CalculateCircumference()
//    {
//        return 2 * PI * Radius;
//    }
//}

//public class Program
//{
//    public static void Main(string[] args)
//    {
//        Console.WriteLine("\n--- Q6. Circle Class with Readonly Radius and Calculations ---");

//        // Create a Circle object
//        Circle circle1 = new Circle(7.5); // Radius of 7.5

//        // Access the read-only property
//        Console.WriteLine($"\nCircle Radius: {circle1.Radius:F2}");

//        // Calculate and print the results
//        Console.WriteLine("\n--- Calculations ---");
//        Console.WriteLine($"Area (π * r²):             {circle1.CalculateArea():F3}");       // Approx: 176.715
//        Console.WriteLine($"Circumference (2 * π * r): {circle1.CalculateCircumference():F3}"); // Approx: 47.124

//        // Attempting to set the radius directly would result in a compile error:
//        // circle1.Radius = 10.0; // ERROR: Property or indexer 'Circle.Radius' cannot be assigned to

//    }
//}


//Q7.Create an Employee class with a constructor to initialize Name, Salary, and a method to display employee details.
//using System;

//public class Employee
//{
//    // Properties
//    public string Name { get; set; }
//    public decimal Salary { get; set; } // Using decimal for precise monetary values

//    // Q7. Parameterized Constructor
//    // Initializes the Name and Salary properties.
//    public Employee(string name, decimal salary)
//    {
//        this.Name = name;
//        // Ensure salary is non-negative
//        this.Salary = Math.Max(0.00m, salary);
//        Console.WriteLine($"[INFO] Employee object created for {name}.");
//    }

//    // Method to display employee details
//    public void DisplayDetails()
//    {
//        Console.WriteLine("\n--- Employee Details ---");
//        Console.WriteLine($"Name:   {Name}");
//        Console.WriteLine($"Salary: {Salary:C}"); // :C formats the decimal as currency
//        Console.WriteLine(new string('-', 30));
//    }
//}

//public class Program
//{
//    public static void Main(string[] args)
//    {
//        Console.WriteLine("\n--- Q7. Employee Class with Constructor and Display Method ---");

//        // Create an object using the parameterized constructor
//        Employee emp1 = new Employee("Michael Scott", 65000.00m);

//        // Create another object
//        Employee emp2 = new Employee("Dwight Schrute", 72000.50m);

//        // Display the details set by the constructor
//        emp1.DisplayDetails();
//        emp2.DisplayDetails();

//    }
//}


//Q8.Create a Laptop class with constructor overloading for: (Brand, Model) (Brand, Model, Price)
//using System;

//public class Laptop
//{
//    // Properties
//    public string Brand { get; set; }
//    public string Model { get; set; }
//    public decimal Price { get; set; }

//    // Default value for an uninitialized price
//    private const decimal DEFAULT_PRICE = 0.00m;

//    // Q8. Constructor Overloading:

//    // Constructor 1: Brand and Model
//    // Uses 'this()' to call the more detailed constructor, passing the default price.
//    public Laptop(string brand, string model) : this(brand, model, DEFAULT_PRICE)
//    {
//        Console.WriteLine($"[INFO] Constructor 1 called: Brand ('{brand}') and Model ('{model}'). Price set to default.");
//    }

//    // Constructor 2: Brand, Model, and Price (The primary constructor)
//    public Laptop(string brand, string model, decimal price)
//    {
//        this.Brand = brand;
//        this.Model = model;
//        // Ensure price is non-negative
//        this.Price = Math.Max(DEFAULT_PRICE, price);
//        Console.WriteLine($"[INFO] Constructor 2 (Primary) initialized object: {brand} {model}.");
//    }

//    // Method to display laptop details
//    public void DisplayInfo()
//    {
//        Console.WriteLine("\n--- Laptop Details ---");
//        Console.WriteLine($"Brand: {Brand}");
//        Console.WriteLine($"Model: {Model}");
//        Console.WriteLine($"Price: {Price:C}");
//        Console.WriteLine(new string('-', 30));
//    }
//}

//public class Program
//{
//    public static void Main(string[] args)
//    {
//        Console.WriteLine("\n--- Q8. Constructor Overloading (Laptop Class) ---");

//        // 1. Create a laptop using Constructor 1 (Brand, Model)
//        Laptop laptop1 = new Laptop("Dell", "XPS 13");

//        // 2. Create a laptop using Constructor 2 (Brand, Model, Price)
//        Laptop laptop2 = new Laptop("Apple", "MacBook Pro M3", 1999.99m);

//        // Display details
//        laptop1.DisplayInfo();
//        laptop2.DisplayInfo();

//    }
//}

//◆ Destructor Problems
//Q9. Create a Demo class with a constructor that prints "Object Created" and a destructor that prints "Object Destroyed". Create and destroy objects.
//using System;
//using System.Threading; // Used for Thread.Sleep to give the GC a moment to run

//public class Demo
//{
//    private string objectName;

//    // Q9. Constructor
//    public Demo(string name)
//    {
//        this.objectName = name;
//        Console.WriteLine($"\n✅ Constructor: Object '{objectName}' created.");
//    }

//    // Q9. Destructor (Finalizer)
//    // Declared using the tilde (~). This is a special method called by the Garbage Collector (GC).
//    ~Demo()
//    {
//        // This code executes when the GC determines the object is no longer reachable.
//        Console.WriteLine($"\n❌ Destructor: Object '{objectName}' destroyed (Garbage Collected).");
//    }

//    // Optional: Method to simulate work and ensure the object is referenced
//    public void DoWork()
//    {
//        Console.WriteLine($"[STATUS] Object '{objectName}' is currently performing work.");
//    }
//}

//public class Program
//{
//    // A method to encapsulate object creation so that the object reference goes out of scope quickly
//    static void CreateAndForgetObjects()
//    {
//        Console.WriteLine("\n--- Creating objects (References will soon go out of scope) ---");

//        // Objects are created, calling the constructor immediately.
//        Demo objA = new Demo("A");
//        Demo objB = new Demo("B");

//        objA.DoWork(); // Use the object briefly

//        // When this method exits, objA and objB references are gone, making them candidates for garbage collection.
//    }

//    public static void Main(string[] args)
//    {
//        Console.WriteLine("\n--- Q9. Constructor and Destructor Assignment ---");

//        // 1. Call the method to create objects and let their references go out of scope
//        CreateAndForgetObjects();

//        Console.WriteLine("\n--- Waiting for Garbage Collector ---");

//        // 2. Explicitly prompt the Garbage Collector to run
//        // This is necessary in a small program to see the destructor execute quickly.
//        // DO NOT call this in production code; let the GC manage memory automatically.
//        GC.Collect();
//        GC.WaitForPendingFinalizers(); // Wait for finalizers (destructors) to finish

//        // Add a slight delay to allow console output to catch up
//        Thread.Sleep(500);


//    }
//}


//Q10.Create a FileHandler class: Constructor should print "File Opened" Destructor should print "File Closed" (Simulate opening/closing, no actual file needed).
//using System;
//using System.Threading; // Used for Thread.Sleep

//public class FileHandler
//{
//    private string fileName;

//    // Q10. Constructor
//    // Simulates the resource (file) being opened.
//    public FileHandler(string name)
//    {
//        this.fileName = name;
//        Console.WriteLine($"\n✅ CONSTRUCTOR: File '{fileName}' **Opened** for processing.");
//    }

//    // Q10. Destructor (Finalizer)
//    // Declared using the tilde (~). Simulates the resource (file handle) being released/closed.
//    ~FileHandler()
//    {
//        // This is called by the Garbage Collector when the object is finalized.
//        Console.WriteLine($"\n❌ DESTRUCTOR: File '{fileName}' **Closed** (Resource released by GC).");
//    }

//    // Optional: Method to simulate using the file
//    public void ProcessFile()
//    {
//        Console.WriteLine($"[STATUS] File '{fileName}' is currently being read/written...");
//    }
//}

//public class Program
//{
//    // Method to create the object and allow its reference to go out of scope
//    static void SimulateFileUsage()
//    {
//        Console.WriteLine("\n--- Starting File Handler Simulation ---");

//        // Constructor is called immediately upon creation
//        FileHandler handler1 = new FileHandler("config.ini");
//        handler1.ProcessFile();

//        // When this method ends, 'handler1' goes out of scope, making the object eligible for garbage collection.
//    }

//    public static void Main(string[] args)
//    {
//        Console.WriteLine("\n--- Q10. Constructor and Destructor (File Simulation) ---");

//        // 1. Create the object and release the reference
//        SimulateFileUsage();

//        Console.WriteLine("\n--- Waiting for Garbage Collector to clean up ---");

//        // 2. Force Garbage Collection to see the destructor execute quickly.
//        GC.Collect();
//        GC.WaitForPendingFinalizers();

//        // Add a slight delay for clean console output
//        Thread.Sleep(500);


//    }
//}

//Q11.Create a Connection class: Constructor Initialize connection (print "Connection Established") Destructor Print "Connection Closed",
//using System;
//using System.Threading; // Used for Thread.Sleep

//public class Connection
//{
//    private string connectionId;

//    // Q11. Constructor
//    // Simulates the resource (connection) being established.
//    public Connection(string id)
//    {
//        this.connectionId = id;
//        Console.WriteLine($"\n✅ CONSTRUCTOR: Connection '{connectionId}' **Established**.");
//    }

//    // Q11. Destructor (Finalizer)
//    // Declared using the tilde (~). Simulates the resource being closed/released.
//    ~Connection()
//    {
//        // This is called by the Garbage Collector when the object is finalized.
//        Console.WriteLine($"\n❌ DESTRUCTOR: Connection '{connectionId}' **Closed** (Resource released by GC).");
//    }

//    // Optional: Method to simulate using the connection
//    public void UseConnection()
//    {
//        Console.WriteLine($"[STATUS] Connection '{connectionId}' is currently active and processing data.");
//    }
//}

//public class Program
//{
//    // Method to create the object and allow its reference to go out of scope
//    static void SimulateConnectionUsage()
//    {
//        Console.WriteLine("\n--- Starting Connection Simulation ---");

//        // Constructor is called immediately
//        Connection conn1 = new Connection("DB-001");
//        conn1.UseConnection();

//        // When this method ends, 'conn1' goes out of scope, making the object eligible for garbage collection.
//    }

//    public static void Main(string[] args)
//    {
//        Console.WriteLine("\n--- Q11. Constructor and Destructor (Connection Simulation) ---");

//        // 1. Create the object and release the reference
//        SimulateConnectionUsage();

//        Console.WriteLine("\n--- Waiting for Garbage Collector to clean up ---");

//        // 2. Force Garbage Collection to see the destructor execute quickly.
//        // In a real application, the GC handles this automatically.
//        GC.Collect();
//        GC.WaitForPendingFinalizers();

//        // Add a slight delay for clean console output
//        Thread.Sleep(500);


//    }
//}

//◆ Advanced Challenge Problems

//Q12. Create a Student ReportCard class: Constructor Initialize Name, RollNo, Marks[] Methods Calculate Total, Percentage, Grade Destructor Print "Report Card Destroyed"
//using System;
//using System.Collections.Generic;
//using System.Linq; // Required for Sum() method
//using System.Threading; // Used for Thread.Sleep and GC demo

//public class StudentReportCard
//{
//    // Properties
//    public string StudentName { get; private set; }
//    public int RollNo { get; private set; }
//    public List<int> Marks { get; private set; }
//    public int TotalMarks { get; private set; }
//    public double Percentage { get; private set; }
//    public string Grade { get; private set; }

//    // Constants
//    private const int MAX_MARKS_PER_SUBJECT = 100;
//    private const int SUBJECT_COUNT = 5;
//    private const int MAX_POSSIBLE_MARKS = MAX_MARKS_PER_SUBJECT * SUBJECT_COUNT;

//    // Q12. Parameterized Constructor
//    public StudentReportCard(string name, int rollNo, List<int> marks)
//    {
//        // 1. Initialize properties
//        this.StudentName = name;
//        this.RollNo = rollNo;

//        // Validation check
//        if (marks.Count != SUBJECT_COUNT)
//        {
//            throw new ArgumentException($"Marks list must contain exactly {SUBJECT_COUNT} subjects.");
//        }
//        this.Marks = marks;

//        // 2. Perform calculations
//        CalculateReport();

//        Console.WriteLine($"\n✅ CONSTRUCTOR: Report Card created for {StudentName} (Roll No: {RollNo}).");
//    }

//    // Q12. Destructor (Finalizer)
//    ~StudentReportCard()
//    {
//        // This is called by the Garbage Collector when the object is finalized.
//        Console.WriteLine($"\n❌ DESTRUCTOR: Report Card for {StudentName} (Roll No: {RollNo}) **Destroyed**.");
//    }

//    // Method to calculate Total, Percentage, and Grade (Called by Constructor)
//    private void CalculateReport()
//    {
//        // Calculate Total Marks
//        TotalMarks = Marks.Sum();

//        // Calculate Percentage
//        Percentage = (double)TotalMarks / MAX_POSSIBLE_MARKS * 100;

//        // Assign Grade
//        if (Percentage >= 90)
//        {
//            Grade = "A+ (Excellent)";
//        }
//        else if (Percentage >= 80)
//        {
//            Grade = "A (Very Good)";
//        }
//        else if (Percentage >= 70)
//        {
//            Grade = "B (Good)";
//        }
//        else if (Percentage >= 60)
//        {
//            Grade = "C (Average)";
//        }
//        else if (Percentage >= 50)
//        {
//            Grade = "D (Pass)";
//        }
//        else
//        {
//            Grade = "F (Fail)";
//        }
//    }

//    // Method to display the final report card
//    public void DisplayReportCard()
//    {
//        Console.WriteLine("\n=================================================");
//        Console.WriteLine($"\tSTUDENT REPORT CARD: {StudentName}");
//        Console.WriteLine($"\tRoll No: {RollNo}");
//        Console.WriteLine("=================================================");

//        Console.WriteLine($"Subject Marks: {string.Join(", ", Marks)} (Max {MAX_MARKS_PER_SUBJECT} each)");

//        Console.WriteLine(new string('-', 49));
//        Console.WriteLine($"TOTAL MARKS:   {TotalMarks} / {MAX_POSSIBLE_MARKS}");
//        Console.WriteLine($"PERCENTAGE:    {Percentage:F2}%");
//        Console.WriteLine($"GRADE:         {Grade}");
//        Console.WriteLine("=================================================");
//    }
//}

//public class Program
//{
//    // Helper method to create object and allow reference to go out of scope
//    static void CreateReportCard()
//    {
//        // Example with A Grade
//        List<int> marks1 = new List<int> { 95, 88, 76, 92, 89 }; // Total 440, Percentage 88.00%
//        StudentReportCard student1 = new StudentReportCard("Alice Johnson", 101, marks1);
//        student1.DisplayReportCard();
//    }

//    public static void Main(string[] args)
//    {
//        Console.WriteLine("\n--- Q12. Student Report Card with Constructor and Destructor ---");

//        // 1. Create the object and release the reference
//        CreateReportCard();

//        Console.WriteLine("\n--- Program Continuing ---");

//        // 2. Force Garbage Collection to demonstrate the destructor executing
//        Console.WriteLine("--- FORCING GC RUN... ---");
//        GC.Collect();
//        GC.WaitForPendingFinalizers();

//        // Add a slight delay for clean console output
//        Thread.Sleep(500);

//    }
//}

//Q13.Create a Shopping Cart class: Constructor Initialize empty cart Methods AddItem, Removeltem, DisplayItems Destructor Print "Cart Deleted"
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading; // Used for Thread.Sleep and GC demo

//public class ShoppingCart
//{
//    // Nested struct to represent an item's details
//    private struct CartItem
//    {
//        public string Name { get; set; }
//        public decimal Price { get; set; }
//    }

//    // Main Field: A list to hold the CartItem objects
//    private List<CartItem> Items { get; set; }

//    // Unique ID for demonstration purposes
//    private Guid CartId { get; set; }

//    // Q13. Constructor
//    // Initializes the empty shopping cart list.
//    public ShoppingCart()
//    {
//        this.Items = new List<CartItem>();
//        this.CartId = Guid.NewGuid();
//        Console.WriteLine($"\n✅ CONSTRUCTOR: Shopping Cart ({CartId.ToString().Substring(0, 8)}) created and initialized.");
//    }

//    // Q13. Destructor (Finalizer)
//    // Called by the Garbage Collector when the object is finalized.
//    ~ShoppingCart()
//    {
//        Console.WriteLine($"\n❌ DESTRUCTOR: Shopping Cart ({CartId.ToString().Substring(0, 8)}) **Deleted** (Memory reclaimed).");
//    }

//    // Method: AddItem
//    public void AddItem(string name, decimal price)
//    {
//        if (price < 0)
//        {
//            Console.WriteLine($"\n❌ ERROR: Cannot add item with negative price: {name}");
//            return;
//        }

//        CartItem newItem = new CartItem { Name = name, Price = price };
//        Items.Add(newItem);
//        Console.WriteLine($"\n[ACTION] Added: {name} ({price:C}) to the cart.");
//    }

//    // Method: RemoveItem
//    public bool RemoveItem(string name)
//    {
//        // Find the first item with the matching name (case-insensitive)
//        CartItem? itemToRemove = Items.FirstOrDefault(
//            item => item.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

//        if (itemToRemove != null && Items.Remove((CartItem)itemToRemove))
//        {
//            Console.WriteLine($"\n[ACTION] Successfully removed: {name}.");
//            return true;
//        }

//        Console.WriteLine($"\n[ACTION] Item '{name}' not found in the cart.");
//        return false;
//    }

//    // Method: DisplayItems
//    public void DisplayItems()
//    {
//        Console.WriteLine("\n--- Current Shopping Cart Items ---");
//        if (Items.Count == 0)
//        {
//            Console.WriteLine("The cart is empty.");
//            return;
//        }

//        int itemIndex = 1;
//        decimal totalCost = 0.00m;

//        foreach (var item in Items)
//        {
//            Console.WriteLine($"{itemIndex++}. {item.Name,-20} {item.Price,8:C}");
//            totalCost += item.Price;
//        }
//        Console.WriteLine(new string('-', 32));
//        Console.WriteLine($"TOTAL COST: {totalCost,20:C}");
//    }
//}

//public class Program
//{
//    // Helper method to create object and allow reference to go out of scope
//    static void SimulateShopping()
//    {
//        ShoppingCart cart = new ShoppingCart();

//        cart.AddItem("C# Book", 45.99m);
//        cart.AddItem("Mug", 12.50m);
//        cart.AddItem("C# Book", 45.99m); // Duplicate item
//        cart.AddItem("Sticker Pack", 5.00m);

//        cart.DisplayItems();

//        cart.RemoveItem("Mug");

//        cart.DisplayItems();

//        // When this method ends, the 'cart' reference is lost.
//    }

//    public static void Main(string[] args)
//    {
//        Console.WriteLine("\n--- Q13. Shopping Cart with Constructor and Destructor ---");

//        // 1. Create the object and release the reference
//        SimulateShopping();

//        Console.WriteLine("\n--- Program Continuing (Waiting for GC to clean up) ---");

//        // 2. Force Garbage Collection to see the destructor execute quickly.
//        GC.Collect();
//        GC.WaitForPendingFinalizers();

//        Thread.Sleep(500);

//    }
//}

//Q14.Create a Game class: Constructor Print "Game Started" Destructor Print "Game Over" Add methods to simulate gameplay.
//using System;
//using System.Threading; // Used for Thread.Sleep and GC demo

//public class Game
//{
//    private string title;
//    private int score = 0;

//    // Q14. Constructor
//    // Signals the start of the game and initializes state.
//    public Game(string gameTitle)
//    {
//        this.title = gameTitle;
//        Console.WriteLine($"\n🎮 CONSTRUCTOR: Game '{title}' **Started**. Initializing assets...");
//        this.score = 0;
//    }

//    // Q14. Destructor (Finalizer)
//    // Called by the Garbage Collector when the object is finalized. Signals cleanup.
//    ~Game()
//    {
//        // This is executed when the GC reclaims the memory.
//        Console.WriteLine($"\n💀 DESTRUCTOR: Game '{title}' **Over**. Final score saved: {score}.");
//    }

//    // Method to simulate playing
//    public void Play(int rounds)
//    {
//        Console.WriteLine($"\n--- Playing {title} for {rounds} Rounds ---");
//        Random rand = new Random();
//        for (int i = 1; i <= rounds; i++)
//        {
//            int points = rand.Next(10, 50);
//            score += points;
//            Console.WriteLine($"Round {i}: Earned {points} points. Current Score: {score}");
//            Thread.Sleep(50); // Small pause for effect
//        }
//    }

//    // Method to display current status
//    public void DisplayStatus()
//    {
//        Console.WriteLine($"\n[STATUS] {title} is currently running. Current Score: {score}.");
//    }
//}

//public class Program
//{
//    // Helper method to create object and allow reference to go out of scope
//    static void RunGameSession()
//    {
//        // Constructor is called immediately
//        Game myGame = new Game("Space Invaders Clone");

//        myGame.Play(5);
//        myGame.DisplayStatus();

//        // When this method ends, the 'myGame' reference is lost, making it eligible for GC.
//    }

//    public static void Main(string[] args)
//    {
//        Console.WriteLine("\n--- Q14. Game Class with Constructor and Destructor ---");

//        // 1. Create the object and release the reference
//        RunGameSession();

//        Console.WriteLine("\n--- Program Continuing ---");

//        // 2. Force Garbage Collection to see the destructor execute quickly.
//        Console.WriteLine("--- FORCING GC RUN to trigger Game Over... ---");
//        GC.Collect();
//        GC.WaitForPendingFinalizers();

//        Thread.Sleep(500);


//    }
//}

