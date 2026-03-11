using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace genric_delegates
{
    public class addition
    {
        public void add(int a, int b)
        {
            int c = a + b;
            Console.WriteLine("sum is :" + c);

        }
        public void subtract(int a, int b, int c)
        {
            int d = a + b - c;
            Console.WriteLine("sum is : " + d);
        }
    }
    public class Program
    {
        public static void Main(string[] args)
        {
            //we no need to create a delegate class and method to call the add and subtract method of addition class 
            // and even number of parameters we can pass to the method and we can use the same delegate type Action and Func
            addition result = new addition();
            Action<int,int> a1 = result.add;
            a1(10,20);
            Action<int, int,int> a2 = result.subtract;
            a2(10, 20, 5);
        }
    }
}
