using System;
using System.Globalization;
using System.Reflection;
using System.Text;

namespace BlackJack.ProjectU.Utility;

public static class StringBuilderExtensions
{
	private static readonly char[] ms_digits = new char[16]
	{
		'0', '1', '2', '3', '4', '5', '6', '7', '8', '9',
		'A', 'B', 'C', 'D', 'E', 'F'
	};

	private static readonly uint ms_default_decimal_places = 5u;

	private static readonly char ms_default_pad_char = '0';

	public static StringBuilder Concat(this StringBuilder p1, uint p2, uint p3, char p4, uint p5)
	{
		Debug.Assert(p3 >= 0);
		Debug.Assert(p5 != 0 && p5 <= 16);
		uint num = 0u;
		uint num2 = p2;
		do
		{
			num2 /= p5;
			num++;
		}
		while (num2 != 0);
		p1.Append(p4, (int)Math.Max(p3, num));
		int num3 = p1.Length;
		while (num != 0)
		{
			num3--;
			p1.set_Chars(num3, ms_digits[p2 % p5]);
			p2 /= p5;
			num--;
		}
		return p1;
	}

	public static StringBuilder Concat(this StringBuilder p1, uint p2)
	{
		p1.Concat(p2, 0u, ms_default_pad_char, 10u);
		return p1;
	}

	public static StringBuilder Concat(this StringBuilder p1, uint p2, uint p3)
	{
		p1.Concat(p2, p3, ms_default_pad_char, 10u);
		return p1;
	}

	public static StringBuilder Concat(this StringBuilder p1, uint p2, uint p3, char p4)
	{
		p1.Concat(p2, p3, p4, 10u);
		return p1;
	}

	public static StringBuilder Concat(this StringBuilder p1, int p2, uint p3, char p4, uint p5)
	{
		Debug.Assert(p3 >= 0);
		Debug.Assert(p5 != 0 && p5 <= 16);
		if (p2 < 0)
		{
			p1.Append('-');
			uint p6 = (uint)(-1 - p2 + 1);
			p1.Concat(p6, p3, p4, p5);
		}
		else
		{
			p1.Concat((uint)p2, p3, p4, p5);
		}
		return p1;
	}

	public static StringBuilder Concat(this StringBuilder p1, int p2)
	{
		p1.Concat(p2, 0u, ms_default_pad_char, 10u);
		return p1;
	}

	public static StringBuilder Concat(this StringBuilder p1, int p2, uint p3)
	{
		p1.Concat(p2, p3, ms_default_pad_char, 10u);
		return p1;
	}

	public static StringBuilder Concat(this StringBuilder p1, int p2, uint p3, char p4)
	{
		p1.Concat(p2, p3, p4, 10u);
		return p1;
	}

	public static StringBuilder Concat(this StringBuilder p1, float p2, uint p3, uint p4, char p5)
	{
		Debug.Assert(p4 >= 0);
		if (p3 == 0)
		{
			int p6 = ((!(p2 >= 0f)) ? ((int)(p2 - 0.5f)) : ((int)(p2 + 0.5f)));
			p1.Concat(p6, p4, p5, 10u);
		}
		else
		{
			int num = (int)p2;
			p1.Concat(num, p4, p5, 10u);
			p1.Append('.');
			float num2 = Math.Abs(p2 - (float)num);
			do
			{
				num2 *= 10f;
				if ((double)num2 + 0.5 < 1.0)
				{
					p1.Concat(0u, 0u, '0', 10u);
				}
				p3--;
			}
			while (p3 != 0);
			num2 += 0.5f;
			p1.Concat((uint)num2, 0u, '0', 10u);
		}
		return p1;
	}

	public static StringBuilder Concat(this StringBuilder p1, float p2)
	{
		p1.Concat(p2, ms_default_decimal_places, 0u, ms_default_pad_char);
		return p1;
	}

	public static StringBuilder Concat(this StringBuilder p1, float p2, uint p3)
	{
		p1.Concat(p2, p3, 0u, ms_default_pad_char);
		return p1;
	}

	public static StringBuilder Concat(this StringBuilder p1, float p2, uint p3, uint p4)
	{
		p1.Concat(p2, p3, p4, ms_default_pad_char);
		return p1;
	}

	public static StringBuilder Concat(this StringBuilder p1, double p2, uint p3, uint p4, char p5)
	{
		Debug.Assert(p4 >= 0);
		if (p3 == 0)
		{
			int p6 = ((!(p2 >= 0.0)) ? ((int)(p2 - 0.5)) : ((int)(p2 + 0.5)));
			p1.Concat(p6, p4, p5, 10u);
		}
		else
		{
			int num = (int)p2;
			p1.Concat(num, p4, p5, 10u);
			p1.Append('.');
			double num2 = Math.Abs(p2 - (double)num);
			do
			{
				num2 *= 10.0;
				if (num2 + 0.5 < 1.0)
				{
					p1.Concat(0u, 0u, '0', 10u);
				}
				p3--;
			}
			while (p3 != 0);
			num2 += 0.5;
			p1.Concat((uint)num2, 0u, '0', 10u);
		}
		return p1;
	}

	public static StringBuilder Concat(this StringBuilder p1, double p2)
	{
		p1.Concat(p2, ms_default_decimal_places, 0u, ms_default_pad_char);
		return p1;
	}

	public static StringBuilder Concat(this StringBuilder p1, double p2, uint p3)
	{
		p1.Concat(p2, p3, 0u, ms_default_pad_char);
		return p1;
	}

	public static StringBuilder Concat(this StringBuilder p1, double p2, uint p3, uint p4)
	{
		p1.Concat(p2, p3, p4, ms_default_pad_char);
		return p1;
	}

	public static StringBuilder ConcatFormat<A>(this StringBuilder p1, string p2, A p3) where A : IConvertible
	{
		return p1.ConcatFormat(p2, p3, 0, 0, 0);
	}

	public static StringBuilder ConcatFormat<A, B>(this StringBuilder p1, string p2, A p3, B p4) where A : IConvertible where B : IConvertible
	{
		return p1.ConcatFormat(p2, p3, p4, 0, 0);
	}

	public static StringBuilder ConcatFormat<A, B, C>(this StringBuilder p1, string p2, A p3, B p4, C p5) where A : IConvertible where B : IConvertible where C : IConvertible
	{
		return p1.ConcatFormat(p2, p3, p4, p5, 0);
	}

	public static StringBuilder ConcatFormat<A, B, C, D>(this StringBuilder p1, string p2, A p3, B p4, C p5, D p6) where A : IConvertible where B : IConvertible where C : IConvertible where D : IConvertible
	{
		int num = 0;
		for (int i = 0; i < p2.Length; i++)
		{
			if (p2.get_Chars(i) != '{')
			{
				continue;
			}
			if (num < i)
			{
				p1.Append(p2, num, i - num);
			}
			uint p7 = 10u;
			uint num2 = 0u;
			uint num3 = 5u;
			i++;
			char c = p2.get_Chars(i);
			if (c == '{')
			{
				p1.Append('{');
				i++;
			}
			else
			{
				i++;
				if (p2.get_Chars(i) == ':')
				{
					i++;
					while (p2.get_Chars(i) == '0')
					{
						i++;
						num2++;
					}
					if (p2.get_Chars(i) == 'X')
					{
						i++;
						p7 = 16u;
						if (p2.get_Chars(i) >= '0' && p2.get_Chars(i) <= '9')
						{
							num2 = (uint)(p2.get_Chars(i) - 48);
							i++;
						}
					}
					else if (p2.get_Chars(i) == '.')
					{
						i++;
						num3 = 0u;
						while (p2.get_Chars(i) == '0')
						{
							i++;
							num3++;
						}
					}
				}
				for (; p2.get_Chars(i) != '}'; i++)
				{
				}
				switch (c)
				{
				case '0':
					p1.ConcatFormatValue(p3, num2, p7, num3);
					break;
				case '1':
					p1.ConcatFormatValue(p4, num2, p7, num3);
					break;
				case '2':
					p1.ConcatFormatValue(p5, num2, p7, num3);
					break;
				case '3':
					p1.ConcatFormatValue(p6, num2, p7, num3);
					break;
				default:
					Debug.Assert(p1: false, "Invalid parameter index");
					break;
				}
			}
			num = i + 1;
		}
		if (num < p2.Length)
		{
			p1.Append(p2, num, p2.Length - num);
		}
		return p1;
	}

	private static void ConcatFormatValue<T>(this StringBuilder p1, T p2, uint p3, uint p4, uint p5) where T : IConvertible
	{
		switch (p2.GetTypeCode())
		{
		case TypeCode.UInt32:
		{
			NumberFormatInfo currentInfo4 = NumberFormatInfo.CurrentInfo;
			p1.Concat(p2.ToUInt32(currentInfo4), p3, '0', p4);
			break;
		}
		case TypeCode.Int32:
		{
			NumberFormatInfo currentInfo3 = NumberFormatInfo.CurrentInfo;
			p1.Concat(p2.ToInt32(currentInfo3), p3, '0', p4);
			break;
		}
		case TypeCode.Single:
		{
			NumberFormatInfo currentInfo2 = NumberFormatInfo.CurrentInfo;
			p1.Concat(p2.ToSingle(currentInfo2), p5, p3, '0');
			break;
		}
		case TypeCode.Double:
		{
			NumberFormatInfo currentInfo = NumberFormatInfo.CurrentInfo;
			p1.Concat(p2.ToDouble(currentInfo), p5, p3, '0');
			break;
		}
		case TypeCode.String:
			p1.Append(Convert.ToString(p2));
			break;
		default:
			Debug.Assert(p1: false, $"Unknown parameter type : {p2.GetTypeCode().ToString()}");
			break;
		}
	}

	public static void Empty(this StringBuilder p1)
	{
		p1.Length = 0;
	}

	public static string GetGarbageFreeString(this StringBuilder p1)
	{
		return (string)p1.GetType().GetField("_str", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(p1);
	}

	public static void GarbageFreeClear(this StringBuilder p1)
	{
		p1.Length = 0;
		p1.Append(' ', p1.Capacity);
		p1.Length = 0;
	}
}
