using System;
using System.Text;




#region P1
public class ArrayReverser
{
    public static T[] ReverseArray<T>(T[] inputArray)
    {
        if (inputArray == null)
            throw new ArgumentNullException(nameof(inputArray));

        if (inputArray.Length == 0)
            return inputArray;

        T[] reversedArray = new T[inputArray.Length];

        for (int i = 0; i < inputArray.Length; i++)
        {
            reversedArray[i] = inputArray[inputArray.Length - 1 - i];
        }

        return reversedArray;
    }
}


public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }

    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }
}
#endregion


#region P2
public class GenericStack<T>
{
    private T[] _items;
    private int _top;
    private int _capacity;

    public GenericStack(int capacity = 10)
    {
        _capacity = capacity;
        _items = new T[capacity];
        _top = -1;
    }

    public void Push(T item)
    {
        if (_top == _capacity - 1)
        {
            _capacity *= 2;
            Array.Resize(ref _items, _capacity);
        }

        _items[++_top] = item;
    }

    public T Pop()
    {
        if (IsEmpty())
            throw new InvalidOperationException("Stack is empty");

        return _items[_top--];
    }

    public T Peek()
    {
        if (IsEmpty())
            throw new InvalidOperationException("Stack is empty");

        return _items[_top];
    }

    public bool IsEmpty()
    {
        return _top == -1;
    }

    public int Count()
    {
        return _top + 1;
    }
}
#endregion



#region P3
public class ArraySwapper
{
    public static void SwapElements<T>(T[] array, int index1, int index2)
    {
        if (array == null)
            throw new ArgumentNullException(nameof(array));

        if (index1 < 0 || index1 >= array.Length)
            throw new ArgumentOutOfRangeException(nameof(index1));

        if (index2 < 0 || index2 >= array.Length)
            throw new ArgumentOutOfRangeException(nameof(index2));

        T temp = array[index1];
        array[index1] = array[index2];
        array[index2] = temp;
    }
}


public class Person1
{
    public string Name { get; set; }
    public int Age { get; set; }

    public Person1(string name, int age)
    {
        Name = name;
        Age = age;
    }
}

#endregion



#region P4
public class ArrayMaxFinder
{
    public static T FindMax<T>(T[] array) where T : IComparable<T>
    {
        if (array == null)
            throw new ArgumentNullException(nameof(array));

        if (array.Length == 0)
            throw new ArgumentException("Array cannot be empty");

        T max = array[0];

        for (int i = 1; i < array.Length; i++)
        {
            if (array[i].CompareTo(max) > 0)
            {
                max = array[i];
            }
        }

        return max;
    }
}



public class Person2 : IComparable<Person2>
{
    public string Name { get; set; }
    public int Age { get; set; }

    public Person2(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public int CompareTo(Person2 other)
    {
        if (other == null) return 1;
        return Age.CompareTo(other.Age);
    }
} 
#endregion

class Program
{
    static void Main()
    {
        #region P1
        int[] numbers = { 1, 2, 3, 4, 5 };
        int[] reversedNumbers = ArrayReverser.ReverseArray(numbers);
        Console.WriteLine("Reversed numbers: " + string.Join(", ", reversedNumbers));

        string[] words = { "Good", "VeryGood", "Exellent" };
        string[] reversedWords = ArrayReverser.ReverseArray(words);
        Console.WriteLine("Reversed words: " + string.Join(", ", reversedWords));

        Person[] people = {
            new Person("Mohamed", 25),
            new Person("Ahmed", 30),
            new Person("Ali", 35)
        };
        Person[] reversedPeople = ArrayReverser.ReverseArray(people);
        Console.WriteLine("Reversed people: ");
        foreach (var person in reversedPeople)
        {
            Console.WriteLine($"{person.Name} - {person.Age}");
        }
        #endregion

        #region P2
        GenericStack<int> intStack = new GenericStack<int>();
        intStack.Push(10);
        intStack.Push(20);
        intStack.Push(30);

        Console.WriteLine($"Top element: {intStack.Peek()}");
        Console.WriteLine($"Popped: {intStack.Pop()}");
        Console.WriteLine($"Top element after pop: {intStack.Peek()}");


        GenericStack<string> stringStack = new GenericStack<string>();
        stringStack.Push("Hello");
        stringStack.Push("World");

        Console.WriteLine($"Top element: {stringStack.Peek()}");
        Console.WriteLine($"Popped: {stringStack.Pop()}");
        #endregion

        #region P3
        int[] Numbers = { 1, 2, 3, 4, 5 };
        Console.WriteLine("Before swap: " + string.Join(", ", Numbers));

        ArraySwapper.SwapElements(Numbers, 1, 3);
        Console.WriteLine("After swapping indices 1 and 3: " + string.Join(", ", Numbers));

        string[] word = { "Apple", "Banana", "Cherry", "Date" };
        Console.WriteLine("\nBefore swap: " + string.Join(", ", word));

        ArraySwapper.SwapElements(word, 0, 2);
        Console.WriteLine("After swapping indices 0 and 2: " + string.Join(", ", word));

        Person1[] people1 = {
            new Person1("mohamed", 25),
            new Person1("Ahmed", 30),
            new Person1("omar", 35),
            new Person1("Ali", 28)
        };

        Console.WriteLine("\nBefore swap:");
        foreach (var person in people)
        {
            Console.WriteLine($"{person.Name} - {person.Age}");
        }

        ArraySwapper.SwapElements(people, 1, 3);

        Console.WriteLine("\nAfter swapping indices 1 and 3:");
        foreach (var person in people)
        {
            Console.WriteLine($"{person.Name} - {person.Age}");
        }
        #endregion

        #region P4
        int[] numbers1 = { 5, 2, 8, 1, 9, 3 };
        int maxNumber = ArrayMaxFinder.FindMax(numbers1);
        Console.WriteLine($"Maximum number: {maxNumber}");

        string[] words1 = { "Apple", "Banana", "Cherry", "Date" };
        string maxWord = ArrayMaxFinder.FindMax(words1);
        Console.WriteLine($"Maximum word: {maxWord}");

        DateTime[] dates = {
            new DateTime(2023, 1, 15),
            new DateTime(2023, 3, 10),
            new DateTime(2023, 2, 5),
            new DateTime(2023, 4, 20)
        };
        DateTime maxDate = ArrayMaxFinder.FindMax(dates);
        Console.WriteLine($"Maximum date: {maxDate:yyyy-MM-dd}");

        Person2[] people2 = {
            new Person2("Mohamed", 25),
            new Person2("Ahmed", 30),
            new Person2("Ali", 35),
            new Person2("Omar", 28)
        };
        Person2 maxPerson2 = ArrayMaxFinder.FindMax(people2);
        Console.WriteLine($"Person with maximum age: {maxPerson2.Name} - {maxPerson2.Age}"); 
        #endregion
    }
}