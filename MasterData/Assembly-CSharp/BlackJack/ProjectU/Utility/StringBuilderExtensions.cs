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

	public static StringBuilder Concat(this StringBuilder _1, uint _1, uint _1, char _1, uint _1)
	{
		Debug.Assert(_1 >= 0);
		Debug.Assert(_1 != 0 && _1 <= 16);
		uint num = 0u;
		uint num2 = _1;
		do
		{
			num2 /= _1;
			num++;
		}
		while (num2 != 0);
		_1.Append(_1, (int)Math.Max(_1, num));
		int num3 = _1.Length;
		while (num != 0)
		{
			num3--;
			_1.set_Chars(num3, ms_digits[_1 % _1]);
			_1 /= _1;
			num--;
		}
		return _1;
	}

	public static StringBuilder Concat(this StringBuilder _1, uint _1)
	{
		_1.Concat(_1, 0u, ms_default_pad_char, 10u);
		return _1;
	}

	public static StringBuilder Concat(this StringBuilder _1, uint _1, uint _1)
	{
		_1.Concat(_1, _1, ms_default_pad_char, 10u);
		return _1;
	}

	public static StringBuilder Concat(this StringBuilder _1, uint _1, uint _1, char _1)
	{
		_1.Concat(_1, _1, _1, 10u);
		return _1;
	}

	public static StringBuilder Concat(this StringBuilder _1, int _1, uint _1, char _1, uint _1)
	{
		Debug.Assert(_1 >= 0);
		Debug.Assert(_1 != 0 && _1 <= 16);
		if (_1 < 0)
		{
			_1.Append('-');
			uint num = (uint)(-1 - _1 + 1);
			_1.Concat(num, _1, _1, _1);
		}
		else
		{
			_1.Concat((uint)_1, _1, _1, _1);
		}
		return _1;
	}

	public static StringBuilder Concat(this StringBuilder _1, int _1)
	{
		_1.Concat(_1, 0u, ms_default_pad_char, 10u);
		return _1;
	}

	public static StringBuilder Concat(this StringBuilder _1, int _1, uint _1)
	{
		_1.Concat(_1, _1, ms_default_pad_char, 10u);
		return _1;
	}

	public static StringBuilder Concat(this StringBuilder _1, int _1, uint _1, char _1)
	{
		_1.Concat(_1, _1, _1, 10u);
		return _1;
	}

	public static StringBuilder Concat(this StringBuilder _1, float _1, uint _1, uint _1, char _1)
	{
		Debug.Assert(_1 >= 0);
		if (_1 == 0)
		{
			int num = ((!(_1 >= 0f)) ? ((int)(_1 - 0.5f)) : ((int)(_1 + 0.5f)));
			_1.Concat(num, _1, _1, 10u);
		}
		else
		{
			int num2 = (int)_1;
			_1.Concat(num2, _1, _1, 10u);
			_1.Append('.');
			float num3 = Math.Abs(_1 - (float)num2);
			do
			{
				num3 *= 10f;
				if ((double)num3 + 0.5 < 1.0)
				{
					_1.Concat(0u, 0u, '0', 10u);
				}
				_1--;
			}
			while (_1 != 0);
			num3 += 0.5f;
			_1.Concat((uint)num3, 0u, '0', 10u);
		}
		return _1;
	}

	public static StringBuilder Concat(this StringBuilder _1, float _1)
	{
		_1.Concat(_1, ms_default_decimal_places, 0u, ms_default_pad_char);
		return _1;
	}

	public static StringBuilder Concat(this StringBuilder _1, float _1, uint _1)
	{
		_1.Concat(_1, _1, 0u, ms_default_pad_char);
		return _1;
	}

	public static StringBuilder Concat(this StringBuilder _1, float _1, uint _1, uint _1)
	{
		_1.Concat(_1, _1, _1, ms_default_pad_char);
		return _1;
	}

	public static StringBuilder Concat(this StringBuilder _1, double _1, uint _1, uint _1, char _1)
	{
		Debug.Assert(_1 >= 0);
		if (_1 == 0)
		{
			int num = ((!(_1 >= 0.0)) ? ((int)(_1 - 0.5)) : ((int)(_1 + 0.5)));
			_1.Concat(num, _1, _1, 10u);
		}
		else
		{
			int num2 = (int)_1;
			_1.Concat(num2, _1, _1, 10u);
			_1.Append('.');
			double num3 = Math.Abs(_1 - (double)num2);
			do
			{
				num3 *= 10.0;
				if (num3 + 0.5 < 1.0)
				{
					_1.Concat(0u, 0u, '0', 10u);
				}
				_1--;
			}
			while (_1 != 0);
			num3 += 0.5;
			_1.Concat((uint)num3, 0u, '0', 10u);
		}
		return _1;
	}

	public static StringBuilder Concat(this StringBuilder _1, double _1)
	{
		_1.Concat(_1, ms_default_decimal_places, 0u, ms_default_pad_char);
		return _1;
	}

	public static StringBuilder Concat(this StringBuilder _1, double _1, uint _1)
	{
		_1.Concat(_1, _1, 0u, ms_default_pad_char);
		return _1;
	}

	public static StringBuilder Concat(this StringBuilder _1, double _1, uint _1, uint _1)
	{
		_1.Concat(_1, _1, _1, ms_default_pad_char);
		return _1;
	}

	public static StringBuilder ConcatFormat<A>(this StringBuilder _1, string _1, A _1) where A : IConvertible
	{
		return _1.ConcatFormat(_1, _1, 0, 0, 0);
	}

	public static StringBuilder ConcatFormat<A, B>(this StringBuilder _1, string _1, A _1, B _1) where A : IConvertible where B : IConvertible
	{
		return _1.ConcatFormat(_1, _1, _1, 0, 0);
	}

	public static StringBuilder ConcatFormat<A, B, C>(this StringBuilder _1, string _1, A _1, B _1, C _1) where A : IConvertible where B : IConvertible where C : IConvertible
	{
		return _1.ConcatFormat(_1, _1, _1, _1, 0);
	}

	public static StringBuilder ConcatFormat<A, B, C, D>(this StringBuilder _1, string _1, A _1, B _1, C _1, D _1) where A : IConvertible where B : IConvertible where C : IConvertible where D : IConvertible
	{
		int num = 0;
		for (int i = 0; i < _1.Length; i++)
		{
			if (_1.get_Chars(i) != '{')
			{
				continue;
			}
			if (num < i)
			{
				_1.Append(_1, num, i - num);
			}
			uint num2 = 10u;
			uint num3 = 0u;
			uint num4 = 5u;
			i++;
			char c = _1.get_Chars(i);
			if (c == '{')
			{
				_1.Append('{');
				i++;
			}
			else
			{
				i++;
				if (_1.get_Chars(i) == ':')
				{
					i++;
					while (_1.get_Chars(i) == '0')
					{
						i++;
						num3++;
					}
					if (_1.get_Chars(i) == 'X')
					{
						i++;
						num2 = 16u;
						if (_1.get_Chars(i) >= '0' && _1.get_Chars(i) <= '9')
						{
							num3 = (uint)(_1.get_Chars(i) - 48);
							i++;
						}
					}
					else if (_1.get_Chars(i) == '.')
					{
						i++;
						num4 = 0u;
						while (_1.get_Chars(i) == '0')
						{
							i++;
							num4++;
						}
					}
				}
				for (; _1.get_Chars(i) != '}'; i++)
				{
				}
				switch (c)
				{
				case '0':
					_1.ConcatFormatValue(_1, num3, num2, num4);
					break;
				case '1':
					_1.ConcatFormatValue(_1, num3, num2, num4);
					break;
				case '2':
					_1.ConcatFormatValue(_1, num3, num2, num4);
					break;
				case '3':
					_1.ConcatFormatValue(_1, num3, num2, num4);
					break;
				default:
					Debug.Assert(_1: false, "Invalid parameter index");
					break;
				}
			}
			num = i + 1;
		}
		if (num < _1.Length)
		{
			_1.Append(_1, num, _1.Length - num);
		}
		return _1;
	}

	private static void ConcatFormatValue<T>(this StringBuilder _1, T _1, uint _1, uint _1, uint _1) where T : IConvertible
	{
		switch (_1.GetTypeCode())
		{
		case TypeCode.UInt32:
		{
			NumberFormatInfo currentInfo4 = NumberFormatInfo.CurrentInfo;
			_1.Concat(_1.ToUInt32(currentInfo4), _1, '0', _1);
			break;
		}
		case TypeCode.Int32:
		{
			NumberFormatInfo currentInfo3 = NumberFormatInfo.CurrentInfo;
			_1.Concat(_1.ToInt32(currentInfo3), _1, '0', _1);
			break;
		}
		case TypeCode.Single:
		{
			NumberFormatInfo currentInfo2 = NumberFormatInfo.CurrentInfo;
			_1.Concat(_1.ToSingle(currentInfo2), _1, _1, '0');
			break;
		}
		case TypeCode.Double:
		{
			NumberFormatInfo currentInfo = NumberFormatInfo.CurrentInfo;
			_1.Concat(_1.ToDouble(currentInfo), _1, _1, '0');
			break;
		}
		case TypeCode.String:
			_1.Append(Convert.ToString(_1));
			break;
		default:
			Debug.Assert(_1: false, $"Unknown parameter type : {_1.GetTypeCode().ToString()}");
			break;
		}
	}

	public static void Empty(this StringBuilder _1)
	{
		_1.Length = 0;
	}

	public static string GetGarbageFreeString(this StringBuilder _1)
	{
		return (string)_1.GetType().GetField("_str", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(_1);
	}

	public static void GarbageFreeClear(this StringBuilder _1)
	{
		_1.Length = 0;
		_1.Append(' ', _1.Capacity);
		_1.Length = 0;
	}
}
