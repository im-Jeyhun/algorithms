using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algos
{
    public struct CustomBigInteger
    {
        private List<int> digits = new List<int>();

        public CustomBigInteger(string number)
        {
            for (int i = number.Length-1; i >=0; i--)
            {
                digits.Add(number[i]-'0');
            }
        }

        public CustomBigInteger(int number) : this(number.ToString()) { }


        public static CustomBigInteger Add(CustomBigInteger a, CustomBigInteger b)
        {
            List<int> result = new List<int>();
            int carry = 0;
            int n = Math.Max(a.digits.Count, b.digits.Count);

            for (int i = 0; i < n; i++)
            {
                int x = (i < a.digits.Count) ? a.digits[i] : 0;
                int y = (i < b.digits.Count) ? b.digits[i] : 0;

                int sum = x + y + carry;
                result.Add(sum % 10);
                carry = sum / 10;
            }

            if (carry > 0) result.Add(carry);

            return new CustomBigInteger(result);
        }

        public static CustomBigInteger Multiply(CustomBigInteger a, CustomBigInteger b)
        {
            int[] result = new int[a.digits.Count + b.digits.Count];

            for (int i = 0; i < a.digits.Count; i++)
            {
                int carry = 0;
                for (int j = 0; j < b.digits.Count; j++)
                {
                    int mul = a.digits[i] * b.digits[j] + result[i + j] + carry;
                    result[i + j] = mul % 10;
                    carry = mul / 10;
                }
                if (carry > 0)
                    result[i + b.digits.Count] += carry;
            }

            return new CustomBigInteger(result);
        }

        private CustomBigInteger(List<int> digits) { this.digits = digits; }
        private CustomBigInteger(int[] digitsArray) { digits = new List<int>(digitsArray); Trim(); }

        private void Trim()
        {
            for (int i = digits.Count - 1; i > 0 && digits[i] == 0; i--)
                digits.RemoveAt(i);
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            for (int i = digits.Count - 1; i >= 0; i--)
                sb.Append(digits[i]);
            return sb.ToString();
        }

    }
}
