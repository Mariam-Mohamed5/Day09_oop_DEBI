#region problem01

//using System;

//enum Weekdays
//{
//    Monday = 1,
//    Tuesday,
//    Wednesday,
//    Thursday,
//    Friday
//}

//class Program
//{
//    static void Main()
//    {
//        foreach (Weekdays day in Enum.GetValues(typeof(Weekdays)))
//        {
//            Console.WriteLine($"{day} = {(int)day}");
//        }
//    }
//}
//Answer:
//Explicitly assigning values to enum members helps control their values and makes the code more readable. It is also useful when working with databases, APIs, or external systems that expect specific numeric values. 
#endregion

#region problem02
//using System;

//enum Grades : short
//{
//    A = 4,
//    B = 3,
//    C = 2,
//    D = 1,
//    F = -1
//}

//class Program
//{
//    static void Main()
//    {
//        foreach (Grades grade in Enum.GetValues(typeof(Grades)))
//        {
//            Console.WriteLine($"{grade} = {(short)grade}");
//        }
//    }
//}

//Answer:

//The compiler gives an error if the assigned constant value is outside the range of the underlying type. For example, a short can store values from -32768 to 32767, so values outside this range are not allowed. 
#endregion

#region problem03
//using System;

//class Person
//{
//    public string Name { get; set; }

//    public virtual string Department { get; set; }

//    public Person(string name, string department)
//    {
//        Name = name;
//        Department = department;
//    }

//    public void DisplayInfo()
//    {
//        Console.WriteLine($"Name: {Name}");
//        Console.WriteLine($"Department: {Department}");
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Person p1 = new Person("Mariam", "Computer Science");
//        Person p2 = new Person("Ahmed", "Engineering");

//        p1.DisplayInfo();
//        p2.DisplayInfo();
//    }
//}
//Answer:

//The virtual keyword allows a property to be overridden in a derived class. It supports polymorphism and allows child classes to provide their own implementation of the property. 
#endregion

#region problem04
//using System;

//class Person
//{
//    public virtual decimal Salary { get; set; } = 5000;
//}

//class Employee : Person
//{
//    public sealed override decimal Salary { get; set; } = 7000;
//}

//class Manager : Employee
//{
//    public void DisplaySalary()
//    {
//        Console.WriteLine($"Salary: {Salary}");
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Manager manager = new Manager();
//        manager.DisplaySalary();
//    }
//}
//Answer:
//Because the sealed keyword prevents further overriding in derived classes. It is used to protect the implementation and prevent other classes from changing its behavior. 
#endregion

#region problem05
//using System;

//class Utility
//{
//    public static double CalculatePerimeter(double length, double width)
//    {
//        return 2 * (length + width);
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        double result = Utility.CalculatePerimeter(10, 5);

//        Console.WriteLine($"Perimeter = {result}");
//    }
//}
//Answer:
//Static members belong to the class itself and can be accessed using the class name without creating an object.

//Object members belong to individual objects, so we need to create an instance of the class to access them. 
#endregion

#region problem06
//using System;

//struct ComplexNumber
//{
//    public double Real;
//    public double Imaginary;

//    public ComplexNumber(double real, double imaginary)
//    {
//        Real = real;
//        Imaginary = imaginary;
//    }

//    public static ComplexNumber operator *(ComplexNumber c1, ComplexNumber c2)
//    {
//        double real = (c1.Real * c2.Real) -
//                      (c1.Imaginary * c2.Imaginary);

//        double imaginary = (c1.Real * c2.Imaginary) +
//                           (c1.Imaginary * c2.Real);

//        return new ComplexNumber(real, imaginary);
//    }

//    public void Display()
//    {
//        Console.WriteLine($"{Real} + {Imaginary}i");
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        ComplexNumber c1 = new ComplexNumber(2, 3);
//        ComplexNumber c2 = new ComplexNumber(4, 5);

//        ComplexNumber result = c1 * c2;

//        result.Display();
//    }
//}
//Answer:

//No, not all operators can be overloaded in C#. Some operators, such as the assignment operator (=), member access operator (.), and conditional logical operators, cannot be overloaded directly.

//C# only allows overloading specific operators to keep the language behavior clear and consistent. 
#endregion

#region problem07
//using System;

//enum Gender : byte
//{
//    Male,
//    Female,
//    Other
//}

//class Program
//{
//    static void Main()
//    {
//        Gender gender = Gender.Female;

//        Console.WriteLine($"Gender: {gender}");
//        Console.WriteLine($"Value: {(byte)gender}");

//        Console.WriteLine($"Gender Size: {sizeof(Gender)} bytes");
//        Console.WriteLine($"Default int Size: {sizeof(int)} bytes");
//    }
//}
//Answer:
//We should consider changing the underlying type when memory usage is important or when the enum needs to match specific values from a database, file, or external system.

//For example, using byte instead of int can save memory when the enum has a small number of values. 
#endregion

#region problem08
//using System;

//class Utility
//{
//    public static double CelsiusToFahrenheit(double celsius)
//    {
//        return (celsius * 9 / 5) + 32;
//    }

//    public static double FahrenheitToCelsius(double fahrenheit)
//    {
//        return (fahrenheit - 32) * 5 / 9;
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        double result1 = Utility.CelsiusToFahrenheit(25);
//        double result2 = Utility.FahrenheitToCelsius(77);

//        Console.WriteLine($"Celsius to Fahrenheit: {result1}");
//        Console.WriteLine($"Fahrenheit to Celsius: {result2}");
//    }
//}
//Answer:
//A static class cannot have instance constructors because it cannot be instantiated. It only contains static members that belong to the class itself. 
#endregion

#region problem09
//using System;

//enum Grades
//{
//    A,
//    B,
//    C,
//    D,
//    F
//}

//class Program
//{
//    static void Main()
//    {
//        Console.Write("Enter a grade: ");
//        string input = Console.ReadLine();

//        if (Enum.TryParse(input, true, out Grades grade) &&
//            Enum.IsDefined(typeof(Grades), grade))
//        {
//            Console.WriteLine($"Valid Grade: {grade}");
//        }
//        else
//        {
//            Console.WriteLine("Invalid grade. Please enter A, B, C, D, or F.");
//        }
//    }
//}
//Answer:
//Enum.TryParse is safer when converting strings into enum values because it does not throw an exception when the input is invalid.

//It returns true if the conversion succeeds and false if it fails. It also allows us to work directly with enum values instead of converting everything into integers. 
#endregion

#region problem10
//using System;

//class Employee
//{
//    public int Id { get; set; }
//    public string Name { get; set; }

//    public Employee(int id, string name)
//    {
//        Id = id;
//        Name = name;
//    }

//    public override bool Equals(object obj)
//    {
//        if (obj is Employee other)
//        {
//            return Id == other.Id;
//        }

//        return false;
//    }

//    public override int GetHashCode()
//    {
//        return Id.GetHashCode();
//    }
//}

//class Helper2<T>
//{
//    public static int SearchArray(T[] arr, T item)
//    {
//        for (int i = 0; i < arr.Length; i++)
//        {
//            if (Equals(arr[i], item))
//                return i;
//        }

//        return -1;
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Employee[] employees =
//        {
//            new Employee(1, "Mariam"),
//            new Employee(2, "Ahmed"),
//            new Employee(3, "Omar")
//        };

//        Employee searchEmployee = new Employee(2, "Another Name");

//        int index = Helper2<Employee>.SearchArray(employees, searchEmployee);

//        Console.WriteLine($"Employee Index: {index}");
//    }
//}
//Answer:
//The Equals method can be overridden to compare objects based on their values.

//For classes, the == operator normally compares references unless it is overloaded.

//For structs, Equals compares values by default, while == must be explicitly overloaded if we want to use it for comparing their values. 
#endregion

#region problem11
//using System;

//class Employee
//{
//    public int Id { get; set; }
//    public string Name { get; set; }

//    public override string ToString()
//    {
//        return $"ID: {Id}, Name: {Name}";
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Employee emp = new Employee
//        {
//            Id = 1,
//            Name = "Mariam"
//        };

//        Console.WriteLine(emp);
//    }
//}
//Answer:

//Overriding ToString is useful because it allows us to control how an object is represented as a string.

//Instead of displaying the class name, we can return meaningful information about the object's properties. 
#endregion

#region problem12
//using System;

//class Helper
//{
//    public static T Max<T>(T a, T b) where T : IComparable<T>
//    {
//        return a.CompareTo(b) > 0 ? a : b;
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Console.WriteLine(Helper.Max(10, 20));

//        Console.WriteLine(Helper.Max(5.5, 3.2));

//        Console.WriteLine(Helper.Max("Apple", "Banana"));
//    }
//}
//Answer:

//Yes, generics can be constrained using the where keyword.

//Example:

//class Helper<T> where T : class
//{
//    public T Value { get; set; }
//}

//This constraint means that T must be a reference type.

//Other constraints include struct, new(), and interface constraints. 
#endregion

#region problem13
//using System;
//using System.Collections.Generic;

//class Helper2<T>
//{
//    public static void ReplaceArray(T[] arr, T oldValue, T newValue)
//    {
//        for (int i = 0; i < arr.Length; i++)
//        {
//            if (EqualityComparer<T>.Default.Equals(arr[i], oldValue))
//            {
//                arr[i] = newValue;
//            }
//        }
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        int[] numbers = { 1, 2, 3, 2, 4 };

//        Helper2<int>.ReplaceArray(numbers, 2, 9);

//        foreach (int n in numbers)
//        {
//            Console.Write(n + " ");
//        }

//        Console.WriteLine();

//        string[] names = { "Ali", "Mariam", "Ali", "Ahmed" };

//        Helper2<string>.ReplaceArray(names, "Ali", "Sara");

//        foreach (string name in names)
//        {
//            Console.Write(name + " ");
//        }
//    }
//}
//Answer:

//A generic method is a method that uses a type parameter and can work with different data types.

//A generic class is a class that uses a type parameter, allowing its properties and methods to work with different data types.

//Generic methods are useful when only one method needs to be generic, while generic classes are useful when the entire class needs to work with different types. 
#endregion

#region proplem14
//using System;

//struct Rectangle
//{
//    public double Length { get; set; }
//    public double Width { get; set; }

//    public Rectangle(double length, double width)
//    {
//        Length = length;
//        Width = width;
//    }

//    public override string ToString()
//    {
//        return $"Length: {Length}, Width: {Width}";
//    }
//}

//class Helper
//{
//    public static void Swap(ref Rectangle r1, ref Rectangle r2)
//    {
//        Rectangle temp = r1;
//        r1 = r2;
//        r2 = temp;
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Rectangle r1 = new Rectangle(10, 5);
//        Rectangle r2 = new Rectangle(20, 8);

//        Console.WriteLine("Before Swapping:");
//        Console.WriteLine(r1);
//        Console.WriteLine(r2);

//        Helper.Swap(ref r1, ref r2);

//        Console.WriteLine("\nAfter Swapping:");
//        Console.WriteLine(r1);
//        Console.WriteLine(r2);
//    }
//}
//Answer:

//A generic Swap method can work with different data types without writing a separate method for each type.

//It reduces code duplication, makes the code easier to maintain, and allows code reuse. 
#endregion

#region problem15
//using System;

//class Department
//{
//    public int Id { get; set; }
//    public string Name { get; set; }

//    public Department(int id, string name)
//    {
//        Id = id;
//        Name = name;
//    }

//    public override bool Equals(object obj)
//    {
//        if (obj is Department other)
//        {
//            return Id == other.Id;
//        }

//        return false;
//    }

//    public override int GetHashCode()
//    {
//        return Id.GetHashCode();
//    }
//}

//class Employee
//{
//    public int Id { get; set; }
//    public string Name { get; set; }
//    public Department Department { get; set; }

//    public Employee(int id, string name, Department department)
//    {
//        Id = id;
//        Name = name;
//        Department = department;
//    }

//    public override bool Equals(object obj)
//    {
//        if (obj is Employee other)
//        {
//            return Department.Equals(other.Department);
//        }

//        return false;
//    }

//    public override int GetHashCode()
//    {
//        return Department.GetHashCode();
//    }
//}

//class Helper2<T>
//{
//    public static int SearchArray(T[] arr, T item)
//    {
//        for (int i = 0; i < arr.Length; i++)
//        {
//            if (Equals(arr[i], item))
//                return i;
//        }

//        return -1;
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Department d1 = new Department(1, "IT");
//        Department d2 = new Department(2, "HR");

//        Employee[] employees =
//        {
//            new Employee(1, "Mariam", d1),
//            new Employee(2, "Ahmed", d2),
//            new Employee(3, "Omar", d1)
//        };

//        Employee searchEmployee = new Employee(
//            10,
//            "Test",
//            new Department(1, "IT")
//        );

//        int index = Helper2<Employee>.SearchArray(employees, searchEmployee);

//        Console.WriteLine($"Search Result Index: {index}");
//    }
//}
//Answer:

//Overriding Equals allows us to compare departments using their IDs instead of comparing object references.

//This means two different Department objects with the same ID will be considered equal, even if they are stored in different memory locations.

//As a result, searches become more accurate when comparing employees by department. 
#endregion

#region problem16
//using System;

//struct CircleStruct
//{
//    public double Radius { get; set; }
//    public string Color { get; set; }

//    public CircleStruct(double radius, string color)
//    {
//        Radius = radius;
//        Color = color;
//    }

//    public static bool operator ==(CircleStruct c1, CircleStruct c2)
//    {
//        return c1.Radius == c2.Radius &&
//               c1.Color == c2.Color;
//    }

//    public static bool operator !=(CircleStruct c1, CircleStruct c2)
//    {
//        return !(c1 == c2);
//    }

//    public override bool Equals(object obj)
//    {
//        if (obj is CircleStruct other)
//        {
//            return this == other;
//        }

//        return false;
//    }

//    public override int GetHashCode()
//    {
//        return HashCode.Combine(Radius, Color);
//    }
//}

//class CircleClass
//{
//    public double Radius { get; set; }
//    public string Color { get; set; }

//    public CircleClass(double radius, string color)
//    {
//        Radius = radius;
//        Color = color;
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        CircleStruct c1 = new CircleStruct(5, "Red");
//        CircleStruct c2 = new CircleStruct(5, "Red");

//        Console.WriteLine("Struct Comparison:");
//        Console.WriteLine(c1 == c2);
//        Console.WriteLine(c1.Equals(c2));

//        CircleClass c3 = new CircleClass(5, "Red");
//        CircleClass c4 = new CircleClass(5, "Red");

//        Console.WriteLine("\nClass Comparison:");
//        Console.WriteLine(c3 == c4);
//        Console.WriteLine(c3.Equals(c4));
//    }
//}
//Answer:

//C# does not automatically overload the == operator for custom structs because the language cannot know which properties should be compared.

//Different structs may need different comparison rules, so the developer must define the operator when needed. 
#endregion
