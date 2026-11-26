using System;
using System.Text;
using Azur.Core.Collection;

namespace XLua.LuaDLL;

public class LuaStringCache
{
	private const int DefaultTempStringLength = 4096;

	private ArcSingleCache<string, string> _cache;

	private string _tempString;

	private int _tempStringCapacity;

	public LuaStringCache(int capacity)
	{
		_cache = new ArcSingleCache<string, string>(OnCreateValue, null, capacity);
		SetTempStringCapacity(4096);
	}

	private void SetTempStringCapacity(int length)
	{
		_tempStringCapacity = length;
		_tempString = new string('\0', length);
	}

	private string OnCreateValue(string key)
	{
		return key;
	}

	public string GetOrCreateString(IntPtr ptr, int len)
	{
		if (ptr == IntPtr.Zero)
		{
			throw new ArgumentNullException("ptr");
		}
		if (len < 0)
		{
			throw new ArgumentException("len");
		}
		if (len == 0)
		{
			return string.Empty;
		}
		WriteToTempString(ptr, len);
		if (!_cache.TryGet(_tempString, out var value))
		{
			value = new string(_tempString);
			_cache.Get(value);
		}
		return value;
	}

	private unsafe void WriteToTempString(IntPtr ptr, int len)
	{
		Encoding encoding = Encoding.Default;
		ReadOnlySpan<byte> bytes = new ReadOnlySpan<byte>((void*)ptr, len);
		int charCount = encoding.GetCharCount(bytes);
		EnsureStringBuffer(charCount);
		fixed (char* tempString = _tempString)
		{
			encoding.GetChars(bytes, new Span<char>(tempString, charCount));
			*(int*)(tempString - 2) = charCount;
			tempString[charCount] = '\0';
		}
	}

	private void EnsureStringBuffer(int len)
	{
		len++;
		if (_tempStringCapacity < len)
		{
			SetTempStringCapacity(Math.Max(len, _tempStringCapacity * 2));
		}
	}
}
