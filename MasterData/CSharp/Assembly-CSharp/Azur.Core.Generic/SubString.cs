using System;
using JetBrains.Annotations;

namespace Azur.Core.Generic;

public struct SubString : IEquatable<SubString>
{
	public static readonly SubString Empty = new SubString(string.Empty);

	private string _fullString;

	private int _start;

	private int _length;

	public string fullString => _fullString;

	public int Length => _length;

	private int end => _start + _length;

	public bool isNullOrEmpty
	{
		get
		{
			if (!string.IsNullOrEmpty(fullString) && _length > 0)
			{
				return _start >= _fullString.Length;
			}
			return true;
		}
	}

	public bool isNull => _fullString == null;

	public char this[int index]
	{
		get
		{
			if (index < 0 || index >= _length)
			{
				throw new IndexOutOfRangeException();
			}
			return _fullString.get_Chars(_start + index);
		}
	}

	public SubString(string fullString, int start = 0, int count = -1)
	{
		_fullString = fullString;
		if (fullString != null)
		{
			_start = (start = Math.Clamp(start, 0, fullString.Length));
			_length = ((count >= 0) ? Math.Min(count, fullString.Length - start) : (fullString.Length - start));
		}
		else
		{
			_start = 0;
			_length = 0;
		}
	}

	public SubString(SubString subString, int start = 0, int count = -1)
	{
		_fullString = subString._fullString;
		if (subString._fullString != null)
		{
			_start = (start = Math.Clamp(start, 0, subString.Length));
			_start += subString._start;
			_length = ((count >= 0) ? Math.Min(count, subString.Length - start) : (subString.Length - start));
		}
		else
		{
			_start = 0;
			_length = 0;
		}
	}

	public int Count(char c)
	{
		if (isNullOrEmpty)
		{
			return 0;
		}
		int num = end;
		int num2 = 0;
		for (int i = _start; i < num; i++)
		{
			if (fullString.get_Chars(i) == c)
			{
				num2++;
			}
		}
		return num2;
	}

	public int Find(char c, int subIndex)
	{
		return fullString.IndexOf(c, _start + subIndex, _length - subIndex);
	}

	public SubString Substring(int start, int length = -1)
	{
		if (fullString == null || start < 0 || start >= _length)
		{
			throw new ArgumentOutOfRangeException();
		}
		return new SubString(this, start, length);
	}

	public ReadOnlySpan<char> AsSpan()
	{
		return fullString.AsSpan(_start, Length);
	}

	public ReadOnlySpan<char> AsSpan(int start, int length = -1)
	{
		if (fullString == null || start < 0 || start >= _length || start + length > _length)
		{
			throw new ArgumentOutOfRangeException();
		}
		length = ((length >= 0) ? length : (fullString.Length - start));
		return fullString.AsSpan(_start + start, length);
	}

	public static bool IsNullOrEmpty(SubString subString)
	{
		return subString.isNullOrEmpty;
	}

	public static implicit operator SubString(string value)
	{
		return new SubString(value);
	}

	public static bool operator ==(SubString a, SubString b)
	{
		if (a._length != b._length)
		{
			return false;
		}
		if (a._fullString == b._fullString && a._start == b._start)
		{
			return true;
		}
		return a.AsSpan() == b.AsSpan();
	}

	public static bool operator !=(SubString a, SubString b)
	{
		return !(a == b);
	}

	public static bool operator ==(SubString? a, SubString? b)
	{
		if (!a.HasValue)
		{
			if (b.HasValue)
			{
				return !b.Value.isNull;
			}
			return true;
		}
		if (!b.HasValue)
		{
			return !a.Value.isNull;
		}
		return a.Value == b.Value;
	}

	public static bool operator !=(SubString? a, SubString? b)
	{
		return !(a == b);
	}

	public bool Equals(SubString other)
	{
		return this == other;
	}

	public override int GetHashCode()
	{
		return GetHashCode(AsSpan());
	}

	public static int GetHashCode(ReadOnlySpan<char> span)
	{
		uint num = 2166136261u;
		for (int i = 0; i < span.Length; i++)
		{
			num ^= span.get_Item(i);
			num *= 16777619;
		}
		return (int)num;
	}

	[CanBeNull]
	public override string ToString()
	{
		return _fullString?.Substring(_start, _length);
	}
}
