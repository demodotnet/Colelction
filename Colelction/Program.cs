using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colelction
{
    /*
     * Generics:
     * Generics is similar to c++ templates.
     * Generics was introduced with .net framework 2.0
     * Generic will allow the programmer to decide parameter
     * type at the time of consumption that is in 
     * declartion we will declare it as a Generic type and which can be consumed
     * as int or float,char or double or string according to the
     * requrement.
     * In C#.net we can have generic variable,Generic property,
     * Generic constructor ,Generic Method ,generic class.
     * To  implement generics we will use place holder operator(< >)
     * will type parameter like below.
     * <T>
     * 
     * Generic Function:
     * Genrtic function will implement generics on method or function
     * then we call it as Generic Function
     * syntax:
     * <am><rt><functionname><T>(T<arg>,..)
     * {
     * }
     * Note:
     * We can declare static and instance members are generic members.
     * 
     * note: arithmetic operation cannot be performed generic functions.
     * we can declare functionreturn type as T.
     * we can pass differnent values to generic functions
     * 
     * 
     * 
     */
    class myclass
    {
        internal void Display<T>(T u)
        {
            Console.WriteLine(u);
        }
        internal static void Show<T>(T d, T u)
        {
            Console.WriteLine(d + " " + u);
        }
        internal void print<T, K>(T d, K k)
        {
            Console.WriteLine(d + " " + k);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            myclass obj = new myclass();
            obj.Display<int>(100);
            obj.Display<string>("hello");
            obj.Display<bool>(false);
            myclass.Show<int>(10, 20);
            myclass.Show<string>("ravi", "kumar");
            myclass.Show<double>(15000, 25000);
            obj.print<int, string>(22, "Teja");
            obj.print<string, int>("Teja", 30);
            obj.print<bool, int>(false, 2500);


        }
    }
}
