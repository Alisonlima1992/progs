using System;
using System.Text;

namespace EnemyEditor
{
    public class BigNumber
    {
        private const int Base = 1000;
        private readonly int[] number;

        public BigNumber()
        {
            number = new int[] { 0 };
        }

        public BigNumber(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                number = new int[] { 0 };
                return;
            }

            value = value.Trim().TrimStart('0');
            if (value.Length == 0)
            {
                number = new int[] { 0 };
                return;
            }

            int blocks = (value.Length + 2) / 3;
            number = new int[blocks];

            int end = value.Length;
            for (int i = blocks - 1; i >= 0; i--)
            {
                int start = Math.Max(0, end - 3);
                int len = end - start;
                number[i] = int.Parse(value.Substring(start, len));
                end = start;
            }
        }

        private BigNumber(int[] blocks)
        {
            int last = blocks.Length - 1;
            while (last > 0 && blocks[last] == 0)
                last--;

            number = new int[last + 1];
            Array.Copy(blocks, number, last + 1);
        }

        public BigNumber Add(BigNumber other)
        {
            int max = Math.Max(number.Length, other.number.Length);
            int[] result = new int[max + 1];
            int carry = 0;

            for (int i = 0; i < max; i++)
            {
                int a = i < number.Length ? number[i] : 0;
                int b = i < other.number.Length ? other.number[i] : 0;
                int sum = a + b + carry;
                result[i] = sum % Base;
                carry = sum / Base;
            }

            result[max] = carry;
            return new BigNumber(result);
        }

        public BigNumber Subtract(BigNumber other)
        {
            if (CompareTo(other) < 0)
                throw new InvalidOperationException("Результат вычитания отрицателен.");

            int[] result = new int[number.Length];
            int borrow = 0;

            for (int i = 0; i < number.Length; i++)
            {
                int a = number[i] - borrow;
                int b = i < other.number.Length ? other.number[i] : 0;

                if (a < b)
                {
                    a += Base;
                    borrow = 1;
                }
                else
                {
                    borrow = 0;
                }

                result[i] = a - b;
            }

            return new BigNumber(result);
        }

        public BigNumber Multiply(BigNumber other)
        {
            int[] result = new int[number.Length + other.number.Length];

            for (int i = 0; i < number.Length; i++)
            {
                int carry = 0;
                for (int j = 0; j < other.number.Length; j++)
                {
                    int cur = result[i + j] + number[i] * other.number[j] + carry;
                    result[i + j] = cur % Base;
                    carry = cur / Base;
                }
                result[i + other.number.Length] += carry;
            }

            return new BigNumber(result);
        }

        public BigNumber Divide(BigNumber other)
        {
            if (other.IsZero)
                throw new DivideByZeroException();

            if (CompareTo(other) < 0)
                return new BigNumber();

            int[] result = new int[number.Length];
            int remainder = 0;

            for (int i = number.Length - 1; i >= 0; i--)
            {
                int current = remainder * Base + number[i];
                result[i] = current / other.ToInt();
                remainder = current % other.ToInt();
            }

            return new BigNumber(result);
        }

        public int ToInt()
        {
            int value = 0;
            int multiplier = 1;
            foreach (int block in number)
            {
                value += block * multiplier;
                multiplier *= Base;
            }
            return value;
        }

        public double ToDouble()
        {
            double value = 0;
            double multiplier = 1;
            foreach (int block in number)
            {
                value += block * multiplier;
                multiplier *= Base;
            }
            return value;
        }

        public bool IsZero => number.Length == 1 && number[0] == 0;

        public int CompareTo(BigNumber other)
        {
            if (number.Length != other.number.Length)
                return number.Length.CompareTo(other.number.Length);

            for (int i = number.Length - 1; i >= 0; i--)
            {
                if (number[i] != other.number[i])
                    return number[i].CompareTo(other.number[i]);
            }

            return 0;
        }

        public static BigNumber operator +(BigNumber a, BigNumber b) => a.Add(b);
        public static BigNumber operator -(BigNumber a, BigNumber b) => a.Subtract(b);
        public static BigNumber operator *(BigNumber a, BigNumber b) => a.Multiply(b);
        public static BigNumber operator /(BigNumber a, BigNumber b) => a.Divide(b);

        public static bool operator <(BigNumber a, BigNumber b) => a.CompareTo(b) < 0;
        public static bool operator >(BigNumber a, BigNumber b) => a.CompareTo(b) > 0;
        public static bool operator <=(BigNumber a, BigNumber b) => a.CompareTo(b) <= 0;
        public static bool operator >=(BigNumber a, BigNumber b) => a.CompareTo(b) >= 0;
        public static bool operator ==(BigNumber a, BigNumber b) => a.CompareTo(b) == 0;
        public static bool operator !=(BigNumber a, BigNumber b) => a.CompareTo(b) != 0;

        public override bool Equals(object obj) => obj is BigNumber other && this == other;
        public override int GetHashCode() => ToString().GetHashCode();

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            for (int i = number.Length - 1; i >= 0; i--)
            {
                if (i == number.Length - 1)
                    sb.Append(number[i]);
                else
                    sb.Append(number[i].ToString("D3"));
            }

            return sb.ToString();
        }
    }
}