using System;

namespace Day09C_
{

    #region P4
    class Parent
    {
        public virtual decimal Salary { get; set; }
    }

    class Child : Parent
    {

        public sealed override decimal Salary { get; set; }

        public void DisplaySalary()
        {
            Console.WriteLine($"Salary = {Salary}");
        }
    }
    #endregion



    #region P5
    class Utility
    {
        public static int CalculatePerimeter(int length, int width)
        {
            return 2 * (length + width);
        }
    }
    #endregion


    #region P6
    class ComplexNumber
    {
        public double Real { get; set; }
        public double Imag { get; set; }

        public ComplexNumber(double real, double imag)
        {
            Real = real;
            Imag = imag;
        }

        public static ComplexNumber operator *(ComplexNumber c1, ComplexNumber c2)
        {
            double realPart = (c1.Real * c2.Real) - (c1.Imag * c2.Imag);
            double imagPart = (c1.Real * c2.Imag) + (c1.Imag * c2.Real);

            return new ComplexNumber(realPart, imagPart);
        }


        public override string ToString()
        {
            return $"{Real} + {Imag}i";
        }
    }
    #endregion


    #region P7
    enum GenderInt
    {
        Male,
        Female
    }

    enum GenderByte : byte
    {
        Male,
        Female
    }
    #endregion


    #region P8
    class Utility1
    {

        public static double CelsiusToFahrenheit(double celsius)
        {
            return (celsius * 9 / 5) + 32;
        }


        public static double FahrenheitToCelsius(double fahrenheit)
        {
            return (fahrenheit - 32) * 5 / 9;
        }
    }
    #endregion


    #region P9 Bonus
    enum Grades
    {
        A, B, C, D, F

    }
    #endregion


    #region P10
    class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public Employee(int id, string name)
        {
            Id = id;
            Name = name;
        }


        public override bool Equals(object obj)
        {
            if (obj is Employee other)
            {
                return this.Id == other.Id;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }

        public override string ToString()
        {
            return $"Employee: {Id}, {Name}";
        }
    }


    class Helper2<T>
    {
        public static int SearchArray(T[] array, T value)
        {
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i].Equals(value))
                {
                    return i;
                }
            }
            return -1;
        }
    }
    #endregion


    #region P11
    class Helper
    {
        public static T Max<T>(T a, T b) where T : IComparable<T>
        {
            return (a.CompareTo(b) >= 0) ? a : b;
        }
    }
    #endregion



    #region P12
    class Helper3<T>
    {
        public static void ReplaceArray(T[] array, T oldValue, T newValue)
        {
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i].Equals(oldValue))
                {
                    array[i] = newValue;
                }
            }
        }
    }
    #endregion


    #region P13
    struct Rectangle
    {
        public double Length { get; set; }
        public double Width { get; set; }

        public Rectangle(double length, double width)
        {
            Length = length;
            Width = width;
        }

        public override string ToString()
        {
            return $"Length = {Length}, Width = {Width}";
        }
    }

    class Helper4
    {
        public static void Swap(ref Rectangle r1, ref Rectangle r2)
        {
            Rectangle temp = r1;
            r1 = r2;
            r2 = temp;
        }
    }

    #endregion


    #region P14
    class Department
    {
        public string Name { get; set; }

        public Department(string name)
        {
            Name = name;
        }

        public override bool Equals(object obj)
        {
            if (obj is Department other)
                return this.Name == other.Name;

            return false;
        }

        public override int GetHashCode()
        {
            return Name.GetHashCode();
        }

        public override string ToString()
        {
            return Name;
        }
    }

    class Employee1
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Department Dept { get; set; }

        public Employee1(int id, string name, Department dept)
        {
            Id = id;
            Name = name;
            Dept = dept;
        }

        public override bool Equals(object obj)
        {
            if (obj is Employee1 other)
                return this.Id == other.Id || this.Dept.Equals(other.Dept);

            return false;
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode() ^ Dept.GetHashCode();
        }

        public override string ToString()
        {
            return $"ID: {Id}, Name: {Name}, Department: {Dept}";
        }
    }

    class Helper4<T>
    {
        public static int SearchArray(T[] array, T value)
        {
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i].Equals(value))
                    return i;
            }
            return -1;
        }
    }
    #endregion

    #region P15
    struct Circle
    {
        public double Radius { get; set; }
        public string Color { get; set; }

        public Circle(double radius, string color)
        {
            Radius = radius;
            Color = color;
        }

        public override bool Equals(object obj)
        {
            if (obj is Circle other)
                return this.Radius == other.Radius && this.Color == other.Color;
            return false;
        }

        public override int GetHashCode()
        {
            return Radius.GetHashCode() ^ Color.GetHashCode();
        }

        public static bool operator ==(Circle c01, Circle c02)
        {
            return c01.Radius == c02.Radius && c01.Color == c02.Color;
        }

        public static bool operator !=(Circle c01, Circle c02)
        {
            return !(c01 == c02);
        }

        public override string ToString()
        {
            return $"Radius: {Radius}, Color: {Color}";
        }
    }

    class CircleClass
    {
        public double Radius { get; set; }
        public string Color { get; set; }

        public CircleClass(double radius, string color)
        {
            Radius = radius;
            Color = color;
        }

        public override bool Equals(object obj)
        {
            if (obj is CircleClass other)
                return this.Radius == other.Radius && this.Color == other.Color;
            return false;
        }

        public override int GetHashCode()
        {
            return Radius.GetHashCode() ^ Color.GetHashCode();
        }

        public override string ToString()
        {
            return $"Radius: {Radius}, Color: {Color}";
        }
    } 
    #endregion


    internal class Program
    {
        static void Main(string[] args)
        {

            #region P4
            Child obj = new Child();

            obj.Salary = 5670;

            obj.DisplaySalary();
            #endregion

            #region P5
            int result = Utility.CalculatePerimeter(6, 4);

            Console.WriteLine($"Perimeter of rectangle = {result}");
            #endregion

            #region P6
            ComplexNumber num1 = new ComplexNumber(2, 3);
            ComplexNumber num2 = new ComplexNumber(4, 5);

            ComplexNumber res = num1 * num2;

            Console.WriteLine($"({num1}) * ({num2}) = {result}");
            #endregion

            #region P7
            Console.WriteLine($"Size of GenderInt  = {sizeof(GenderInt)} bytes");
            Console.WriteLine($"Size of GenderByte = {sizeof(GenderByte)} bytes");
            #endregion

            #region P8
            double c = 25;
            double f = Utility1.CelsiusToFahrenheit(c);
            Console.WriteLine($"{c} °C = {f} °F");

            double f2 = 77;
            double c2 = Utility1.FahrenheitToCelsius(f2);
            Console.WriteLine($"{f2} °F = {c2} °C");
            #endregion


            #region P9 Bonus
            Console.Write("Enter a grade (A, B, C, D, F): ");
            string input = Console.ReadLine();


            if (Enum.TryParse<Grades>(input, true, out Grades grade))
            {
                Console.WriteLine($"Valid grade: {grade}");
            }
            else
            {
                Console.WriteLine("Invalid grade entered.");
            }

            #endregion

            #region P10
            Employee[] employees =
               {
            new Employee(1, "Mohamed"),
            new Employee(2, "Sara"),
            new Employee(3, "Omar")
        };

            Employee searchEmp = new Employee(2, "AnyName");

            int index = Helper2<Employee>.SearchArray(employees, searchEmp);

            if (index != -1)
                Console.WriteLine($"Employee found at index {index}: {employees[index]}");
            else
                Console.WriteLine("Employee not found");
            #endregion


            #region P11
            int i1 = 2, i2 = 3;
            Console.WriteLine($"Max({i1}, {i2}) = {Helper.Max(i1, i2)}");

            double d1 = 12.5, d2 = 17.3;
            Console.WriteLine($"Max({d1}, {d2}) = {Helper.Max(d1, d2)}");

            string s1 = "Mohammed", s2 = "Ali";
            Console.WriteLine($"Max({s1}, {s2}) = {Helper.Max(s1, s2)}");
            #endregion


            #region P12
            int[] numbers = { 1, 2, 3, 2, 4, 2, 5 };
            Console.WriteLine("Before Replace (int): " + string.Join(", ", numbers));

            Helper3<int>.ReplaceArray(numbers, 2, 99);

            Console.WriteLine("After Replace (int): " + string.Join(", ", numbers));
            Console.WriteLine();

            string[] names = { "Ali", "Sara", "Ali", "Omar" };
            Console.WriteLine("Before Replace (string): " + string.Join(", ", names));

            Helper3<string>.ReplaceArray(names, "Ali", "Mohamed");

            Console.WriteLine("After Replace (string): " + string.Join(", ", names));
            #endregion

            #region P13
            Rectangle rect1 = new Rectangle(10, 5);
            Rectangle rect2 = new Rectangle(20, 8);

            Console.WriteLine("Before Swap:");
            Console.WriteLine("Rectangle 1: " + rect1);
            Console.WriteLine("Rectangle 2: " + rect2);

            Helper4.Swap(ref rect1, ref rect2);

            Console.WriteLine("\nAfter Swap:");
            Console.WriteLine("Rectangle 1: " + rect1);
            Console.WriteLine("Rectangle 2: " + rect2);
            #endregion

            #region P14
            Department d01 = new Department("HR");
            Department d02 = new Department("IT");
            Department d03 = new Department("Co");

            Employee1[] employees1 =
            {
            new Employee1(1, "Ali", d01),
            new Employee1(2, "Mohamed", d02),
            new Employee1(3, "Omar", d03)
        };

            // Search by Department
            Employee1 searchEmp1 = new Employee1(0, "Any", new Department("IT"));

            int index01 = Helper2<Employee1>.SearchArray(employees1, searchEmp1);

            if (index01 != -1)
                Console.WriteLine($"Employee found at index {index01}: {employees1[index01]}");
            else
                Console.WriteLine("Employee not found");
            #endregion

            #region P15
            Circle s01 = new Circle(5, "Red");
            Circle s02 = new Circle(6, "Green");
            Circle s03 = new Circle(7, "Blue");

            Console.WriteLine("Struct comparison:");
            Console.WriteLine($"s1 == s2 ? {s01 == s02}");
            Console.WriteLine($"s1.Equals(s2) ? {s1.Equals(s2)}");
            Console.WriteLine($"s1 == s3 ? {s01 == s03}");
            Console.WriteLine();


            CircleClass c01 = new CircleClass(5, "Red");
            CircleClass c02 = new CircleClass(5, "Red");
            CircleClass c03 = c01;

            Console.WriteLine("Class comparison:");
            Console.WriteLine($"c01 == c02 ? {c01 == c02}");
            Console.WriteLine($"c01.Equals(c02) ? {c01.Equals(c02)}");
            Console.WriteLine($"c01 == c03 ? {c01 == c03}"); 
            #endregion
        }
    }
}
