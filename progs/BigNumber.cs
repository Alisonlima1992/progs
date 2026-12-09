using System;
using System.Text;

namespace EnemyEditor
{
    public class BigNumber
    {
        private const int Base = 1000;
        private const int Precision = 6;
        private readonly int[] number;
        private readonly int scale;

        public BigNumber()
        {
            number = new int[] { 0 };
            scale = 0;
        }

        public BigNumber(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                number = new int[] { 0 };
                scale = 0;
                return;
            }

            value = value.Trim().Replace(',', '.');
            int dot = value.IndexOf('.');
            int localScale = 0;

            if (dot >= 0)
            {
                string intPart = value.Substring(0, dot);
                string fracPart = value.Substring(dot + 1);
                if (fracPart.Length > Precision)
                    fracPart = fracPart.Substring(0, Precision);
                else
                    fracPart = fracPart.PadRight(Precision, '0');

                localScale = fracPart.Length;
                value = (intPart.Length == 0 ? "0" : intPart) + fracPart;
            }

            value = value.TrimStart('0');
            if (value.Length == 0)
            {
                number = new int[] { 0 };
                scale = 0;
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

            scale = localScale;
        }

        private BigNumber(int[] blocks, int scale)
        {
            int last = blocks.Length - 1;
            while (last > 0 && blocks[last] == 0)
                last--;

            number = new int[last + 1];
            Array.Copy(blocks, number, last + 1);
            this.scale = scale;
        }

        public BigNumber Add(BigNumber other)
        {
            int s = Align(other);
            int max = Math.Max(number.Length, other.number.Length);
            int[] a = ScaleBlocks(number, s);
            int[] b = ScaleBlocks(other.number, s);

            int[] result = new int[max + 1];
            int carry = 0;

            for (int i = 0; i < max; i++)
            {
                int ai = i < a.Length ? a[i] : 0;
                int bi = i < b.Length ? b[i] : 0;
                int sum = ai + bi + carry;
                result[i] = sum % Base;
                carry = sum / Base;
            }
            result[max] = carry;

            return new BigNumber(result, s);
        }

        public BigNumber Subtract(BigNumber other)
        {
            if (CompareTo(other) < 0)
                throw new InvalidOperationException("Результат вычитания отрицателен.");

            int s = Align(other);
            int[] a = ScaleBlocks(number, s);
            int[] b = ScaleBlocks(other.number, s);

            int[] result = new int[a.Length];
            int borrow = 0;

            for (int i = 0; i < a.Length; i++)
            {
                int ai = a[i] - borrow;
                int bi = i < b.Length ? b[i] : 0;

                if (ai < bi)
                {
                    ai += Base;
                    borrow = 1;
                }
                else
                {
                    borrow = 0;
                }

                result[i] = ai - bi;
            }

            return new BigNumber(result, s);
        }

        public BigNumber Multiply(BigNumber other)
        {
            int s = Align(other);
            int[] a = ScaleBlocks(number, s);
            int[] b = ScaleBlocks(other.number, s);

            int[] result = new int[a.Length + b.Length];

            for (int i = 0; i < a.Length; i++)
            {
                int carry = 0;
                for (int j = 0; j < b.Length; j++)
                {
                    int cur = result[i + j] + a[i] * b[j] + carry;
                    result[i + j] = cur % Base;
                    carry = cur / Base;
                }
                result[i + b.Length] += carry;
            }

            return new BigNumber(result, s);
        }

        public BigNumber Divide(BigNumber other)
        {
            if (other.IsZero)
                throw new DivideByZeroException();

            if (CompareTo(other) < 0)
                return new BigNumber();

            int s = Align(other);
            int[] a = ScaleBlocks(number, s);
            int[] b = ScaleBlocks(other.number, s);

            int divisor = 0;
            int mult = 1;
            foreach (int block in b)
            {
                divisor += block * mult;
                mult *= Base;
            }

            int[] result = new int[a.Length];
            int remainder = 0;

            for (int i = a.Length - 1; i >= 0; i--)
            {
                int current = remainder * Base + a[i];
                result[i] = current / divisor;
                remainder = current % divisor;
            }

            return new BigNumber(result, s);
        }

        private int Align(BigNumber other)
        {
            return Math.Max(scale, other.scale);
        }

        private static int[] ScaleBlocks(int[] blocks, int targetScale, int sourceScale = -1)
        {
            if (sourceScale < 0) sourceScale = 0;
            if (targetScale == sourceScale) return blocks;

            int factor = 1;
            for (int i = 0; i < targetScale - sourceScale; i++)
                factor *= 10;

            int[] result = new int[blocks.Length + 2];
            long carry = 0;

            for (int i = 0; i < blocks.Length; i++)
            {
                long cur = (long)blocks[i] * factor + carry;
                result[i] = (int)(cur % Base);
                carry = cur / Base;
            }
            int idx = blocks.Length;
            while (carry > 0)
            {
                result[idx++] = (int)(carry % Base);
                carry /= Base;
            }

            int last = idx - 1;
            while (last > 0 && result[last] == 0) last--;
            int[] trimmed = new int[last + 1];
            Array.Copy(result, trimmed, last + 1);
            return trimmed;
        }

        private int[] ScaleBlocks(int[] blocks, int targetScale)
        {
            return ScaleBlocks(blocks, targetScale, scale);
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
            if (scale > 0) value /= Math.Pow(10, scale);
            return value;
        }

        public bool IsZero => number.Length == 1 && number[0] == 0;

        public int CompareTo(BigNumber other)
        {
            int s = Align(other);
            int[] a = ScaleBlocks(number, s);
            int[] b = ScaleBlocks(other.number, s);

            if (a.Length != b.Length)
                return a.Length.CompareTo(b.Length);

            for (int i = a.Length - 1; i >= 0; i--)
            {
                if (a[i] != b[i])
                    return a[i].CompareTo(b[i]);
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
                if (i == number.Length - 1) sb.Append(number[i]);
                else sb.Append(number[i].ToString("D3"));
            }
            return sb.ToString();
        }
    }
}