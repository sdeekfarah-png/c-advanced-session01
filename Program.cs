using assiment1Advanced;
using System.Security.Cryptography.X509Certificates;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;


    internal class Program
    {
         static void Main(string[] args)
         {

        #region Q1
        //  A generic class is a class that can work with different data types using a type parameter like `<T>`.

        //We use generics to: 
        //- Reuse code with different data types.
        //- Improve type safety.
        //- Reduce code duplication.
        #endregion

        #region Q3
        //Multiple type parameters mean that a generic class can accept more than one type parameter 
        #endregion

        #region Q4

        //A generic method is a method that uses a type parameter like T. It can work with different data types, and the type can be specified when calling the method.

        int x = 10;
        int y = 20;

        Swap(ref x, ref y);

        Console.WriteLine(x); // 20
        Console.WriteLine(y); // 10
        #endregion

        #region Q5
        int max = FindMax(10, 20);

        Console.WriteLine(max);
        #endregion

        #region Q6
        //A generic interface is an interface that uses a type parameter like T. It can work with different data types and helps us reuse code.
        #endregion

        #region Q7
        //The struct constraint restricts a generic type parameter to value types only, such as int, double, bool, and structs.
        Container<int> number = new Container<int>();

        number.Value = 10;
        #endregion

        #region Q8
        //The class constraint restricts a generic type parameter to reference types only, such as string, object, and classes.

        #endregion

        #region Q9
        //The new() constraint requires a generic type to have a public parameterless constructor. It allows us to create objects using new T().
        #endregion

        #region Q10
        //The interface constraint requires a generic type to implement a specific interface. It ensures that the type has the methods and properties defined in that interface.
        #endregion

        #region Q11
        //The base class constraint requires a generic type to be a specific base class or a class derived from it.
        #endregion

        #region Q12
        //We can apply multiple constraints to a generic type using the where keyword and separate the constraints with commas.
        #endregion

        #region Q13
        //The default keyword returns the default value of a generic type. The value depends on the data type.
        #endregion

        #region Q14
        SafeList<int> numbers = new SafeList<int>();

        numbers.Add(10);
        numbers.Add(20);
        numbers.Add(30);

        Console.WriteLine(numbers.Get(1));
        Console.WriteLine(numbers.Get(5));
        #endregion

        #region Q15
        //Covariance allows us to use a more derived type instead of a less derived type.
        //use out key word to specity that the type parameter is used only as out put
        #endregion

        #region Q16
        //Contravariance allows us to use a less derived type instead of a more derived type.
        //use in keyword to specity that the type parameter is used only as in put
        #endregion

        #region Q17


        //Covariance: Uses out and works with return types(output).

        //Contravariance: Uses in and works with method parameters(input).

        #endregion

        #region Q18
        //In generic types, static members are shared between objects of the same type, but each different type has its own copy.
        #endregion

        #region Q19
        //it can inherit from a generic class by specifying the type argument when inheriting from it.
        #endregion

        #region Q20
        //add
        Cache<int, string> cache = new Cache<int, string>();

        cache.Add(1, "Farah", TimeSpan.FromSeconds(10));
        TimeSpan.FromMinutes(5);

        //get

        Console.WriteLine(cache.Get(1));

        //remove 
        cache.Remove(1);

        //contain
        

        Console.WriteLine(cache.Contains(1));
        #endregion



    }
    public static void Swap<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }

    public static T FindMax<T>(T a, T b) where T : IComparable<T>
    {
        if (a.CompareTo(b) > 0)
            return a;
        else
            return b;
    }
    // struct constraint
    public class Container<T> where T : struct
    {
        public T Value { get; set; }
    }

    // class constraint
    public class Container1<T> where T : class
    {
        public T Value { get; set; }
    }

    //new() constraint
    public class Container2<T> where T : new()
    {
        public T CreateObject()
        {
            return new T();
        }
    }

    //interface constraint
    public interface IPrintable
    {
        void Print();
    }

    public class Container3<T> where T : IPrintable
    {
        public void PrintItem(T item)
        {
            item.Print();
        }
    }
    //base class constraint
    public class Animal
    {
        public void Eat()
        {
            Console.WriteLine("Animal is eating");
        }
    }

    public class Containe4r<T> where T : Animal
    {
        public void MakeAnimalEat(T animal)
        {
            animal.Eat();
        }
    }

    //multiple constraint
   

    public class Container5<T> where T : Animal, IPrintable, new()
    {
        public T CreateObject()
        {
            return new T();
        }
    }

    // 14
    internal class SafeList<T>
    {
        private List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
        }

        public T Get(int index)
        {
            if (index >= 0 && index < items.Count)
                return items[index];

            return default;
        }
    }

}

