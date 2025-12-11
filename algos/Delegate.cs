using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algos
{
    public class Delegate
    {
        public delegate int MathOperation(int a, int b);

        public int ExecuteOperation(int a, int b, MathOperation operation)
        {
            return operation(a, b);
        }

        public int Add(int a, int b)
        {
            return a + b;
        }

        public void Show()
        {
            int a = 10; 
            int b = 20;

            var result = ExecuteOperation( a,  b, Add);

            var result2 = ExecuteOperation(a, b, (x, y) => x * y);  
        }
    }
}
