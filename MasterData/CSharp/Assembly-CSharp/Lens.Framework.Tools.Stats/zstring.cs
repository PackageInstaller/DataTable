using System;
using System.Collections.Generic;

namespace Lens.Framework.Tools.Stats;

public class zstring
{
	public class zstring_block : IDisposable
	{
		private readonly Stack<zstring> stack;

		internal zstring_block(int capacity)
		{
			stack = new Stack<zstring>(capacity);
		}

		internal void push(zstring str)
		{
			stack.Push(str);
		}

		internal IDisposable begin()
		{
			return this;
		}

		void IDisposable.Dispose()
		{
			while (stack.Count > 0)
			{
				stack.Pop().dispose();
			}
			g_blocks.Push(this);
			g_open_blocks.Pop();
			if (g_open_blocks.Count > 0)
			{
				g_current_block = g_open_blocks.Peek();
			}
			else
			{
				g_current_block = null;
			}
		}
	}

	private static Queue<zstring>[] g_cache;

	private static Dictionary<int, Queue<zstring>> g_secCache;

	private static Stack<zstring> g_shallowCache;

	private static Stack<zstring_block> g_blocks;

	private static Stack<zstring_block> g_open_blocks;

	private static Dictionary<int, string> g_intern_table;

	public static zstring_block g_current_block;

	private static List<int> g_finds;

	private static zstring[] g_format_args;

	private const int INITIAL_BLOCK_CAPACITY = 32;

	private const int INITIAL_CACHE_CAPACITY = 128;

	private const int INITIAL_STACK_CAPACITY = 48;

	private const int INITIAL_INTERN_CAPACITY = 256;

	private const int INITIAL_OPEN_CAPACITY = 5;

	private const int INITIAL_SHALLOW_CAPACITY = 100;

	private const char NEW_ALLOC_CHAR = 'X';

	private bool isShallow;

	[NonSerialized]
	private string _value;

	[NonSerialized]
	private bool _disposed;

	private static int m_charLen;

	public static Action<string> Log;

	public static uint DecimalAccuracy;

	public int Length => _value.Length;

	public char this[int i]
	{
		get
		{
			return _value.get_Chars(i);
		}
		set
		{
			memcpy(this, value, i);
		}
	}

	private zstring()
	{
		throw new NotSupportedException();
	}

	private zstring(int length)
	{
		_value = new string('X', length);
	}

	private zstring(string value, bool shallow)
	{
		if (!shallow)
		{
			throw new NotSupportedException();
		}
		_value = value;
		isShallow = true;
	}

	static zstring()
	{
		m_charLen = 2;
		Log = null;
		DecimalAccuracy = 1u;
		Initialize(128, 48, 32, 256, 5, 100);
		g_finds = new List<int>(10);
		g_format_args = new zstring[10];
	}

	private void dispose()
	{
		if (_disposed)
		{
			throw new ObjectDisposedException(this);
		}
		if (isShallow)
		{
			g_shallowCache.Push(this);
		}
		else
		{
			Queue<zstring> val = ((g_cache.Length <= Length) ? g_secCache.get_Item(Length) : g_cache[Length]);
			val.Enqueue(this);
		}
		_disposed = true;
	}

	private static zstring get(string value)
	{
		if (value == null)
		{
			return null;
		}
		zstring zstring2 = get(value.Length);
		memcpy(zstring2, value);
		return zstring2;
	}

	private static zstring getShallow(string value)
	{
		if (g_current_block == null)
		{
			throw new InvalidOperationException("nstring 操作必须在一个nstring_block块中。");
		}
		zstring zstring2;
		if (g_shallowCache.Count == 0)
		{
			zstring2 = new zstring(value, shallow: true);
		}
		else
		{
			zstring2 = g_shallowCache.Pop();
			zstring2._value = value;
		}
		zstring2._disposed = false;
		g_current_block.push(zstring2);
		return zstring2;
	}

	private static string __intern(string value)
	{
		int hashCode = value.GetHashCode();
		if (g_intern_table.ContainsKey(hashCode))
		{
			return g_intern_table.get_Item(hashCode);
		}
		string text = new string('X', value.Length);
		memcpy(text, value);
		g_intern_table.Add(hashCode, text);
		return text;
	}

	private static void getStackInCache(int index, out Queue<zstring> outStack)
	{
		if (g_cache.Length > index)
		{
			outStack = g_cache[index];
		}
		else if (!g_secCache.TryGetValue(index, out outStack))
		{
			outStack = new Queue<zstring>(48);
			g_secCache.set_Item(index, outStack);
		}
	}

	private static zstring get(int length)
	{
		if (g_current_block == null || length <= 0)
		{
			throw new InvalidOperationException("zstring 操作必须在一个zstring_block块中。");
		}
		getStackInCache(length, out var outStack);
		zstring zstring2 = ((outStack.Count != 0) ? outStack.Dequeue() : new zstring(length));
		zstring2._disposed = false;
		g_current_block.push(zstring2);
		return zstring2;
	}

	private static int get_digit_count(long value)
	{
		int num = 1;
		while ((value /= 10) > 0)
		{
			num++;
		}
		return num;
	}

	private static uint get_digit_count(uint value)
	{
		uint num = 1u;
		while ((value /= 10) != 0)
		{
			num++;
		}
		return num;
	}

	private static int get_digit_count(int value)
	{
		int num = 1;
		while ((value /= 10) > 0)
		{
			num++;
		}
		return num;
	}

	private static int internal_index_of(string input, char value, int start)
	{
		return internal_index_of(input, value, start, input.Length - start);
	}

	private static int internal_index_of(string input, string value)
	{
		return internal_index_of(input, value, 0, input.Length);
	}

	private static int internal_index_of(string input, string value, int start)
	{
		return internal_index_of(input, value, start, input.Length - start);
	}

	private unsafe static zstring internal_format(string input, int num_args)
	{
		if (input == null)
		{
			throw new ArgumentNullException("value");
		}
		int num = input.Length;
		int num2 = -3;
		while (true)
		{
			num2 = internal_index_of(input, '{', num2 + 3);
			if (num2 == -1)
			{
				break;
			}
			num -= 3;
			int num3 = input.get_Chars(num2 + 1) - 48;
			zstring zstring2 = g_format_args[num3];
			num += zstring2.Length;
		}
		zstring zstring3 = get(num);
		string value = zstring3._value;
		int num4 = 0;
		int num5 = 0;
		int num6 = -3;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		while (true)
		{
			num6 = internal_index_of(input, '{', num6 + 3);
			if (num6 == -1)
			{
				break;
			}
			num5 = num6;
			int num10 = input.get_Chars(num6 + 1) - 48;
			string value2 = g_format_args[num10]._value;
			if (num6 == -1)
			{
				throw new InvalidOperationException("没有发现大括号{ for argument " + value2);
			}
			if (num6 + 2 >= input.Length || input.get_Chars(num6 + 2) != '}')
			{
				throw new InvalidOperationException("没有发现大括号} for argument " + value2);
			}
			fixed (char* ptr = input)
			{
				fixed (char* ptr2 = value)
				{
					int num11 = 0;
					while (num7 < num)
					{
						if (num8 < num6)
						{
							ptr2[num7++] = ptr[num8++];
							num4++;
							continue;
						}
						ptr2[num7++] = value2.get_Chars(num11++);
						num4++;
						if (num11 != value2.Length)
						{
							continue;
						}
						num8 += 3;
						break;
					}
				}
			}
			num9++;
		}
		num5 += 3;
		int num12 = num4;
		int num13 = 0;
		while (num12 < num)
		{
			fixed (char* ptr3 = input)
			{
				fixed (char* ptr4 = value)
				{
					ptr4[num12] = ptr3[num5 + num13];
				}
			}
			num12++;
			num13++;
		}
		return zstring3;
	}

	private unsafe static int internal_index_of(string input, char value, int start, int count)
	{
		if (start < 0 || start >= input.Length)
		{
			return -1;
		}
		if (start + count > input.Length)
		{
			return -1;
		}
		fixed (char* ptr = input)
		{
			int num = start + count;
			for (int i = start; i < num; i++)
			{
				if (ptr[i] == value)
				{
					return i;
				}
			}
			return -1;
		}
	}

	private unsafe static int internal_index_of(string input, string value, int start, int count)
	{
		int length = input.Length;
		if (start < 0 || start >= length)
		{
			throw new ArgumentOutOfRangeException("start");
		}
		if (count < 0 || start + count > length)
		{
			throw new ArgumentOutOfRangeException("count=" + count + " start+count=" + (start + count));
		}
		if (count == 0)
		{
			return -1;
		}
		fixed (char* ptr = input)
		{
			fixed (char* ptr2 = value)
			{
				int num = 0;
				int num2 = start + count;
				for (int i = start; i < num2; i++)
				{
					for (int j = 0; j < value.Length && i + j < length; j++)
					{
						if (ptr[i + j] == ptr2[j])
						{
							num++;
							if (num == value.Length)
							{
								return i;
							}
						}
						else if (num > 0)
						{
							break;
						}
					}
				}
				return -1;
			}
		}
	}

	private static zstring internal_remove(string input, int start, int count)
	{
		if (start < 0 || start >= input.Length)
		{
			throw new ArgumentOutOfRangeException("start=" + start + " Length=" + input.Length);
		}
		if (count < 0 || start + count > input.Length)
		{
			throw new ArgumentOutOfRangeException("count=" + count + " start+count=" + (start + count) + " Length=" + input.Length);
		}
		if (count == 0)
		{
			return input;
		}
		zstring zstring2 = get(input.Length - count);
		internal_remove(zstring2, input, start, count);
		return zstring2;
	}

	private unsafe static void internal_remove(string dst, string src, int start, int count)
	{
		fixed (char* ptr = src)
		{
			fixed (char* ptr2 = dst)
			{
				int i = 0;
				int num = 0;
				for (; i < dst.Length; i++)
				{
					if (i < start || i >= start + count)
					{
						ptr2[num++] = ptr[i];
					}
				}
			}
		}
	}

	private unsafe static zstring internal_replace(string value, string old_value, string new_value)
	{
		if (old_value == null)
		{
			throw new ArgumentNullException("old_value");
		}
		if (new_value == null)
		{
			throw new ArgumentNullException("new_value");
		}
		int num = internal_index_of(value, old_value);
		if (num == -1)
		{
			return value;
		}
		g_finds.Clear();
		g_finds.Add(num);
		while (num + old_value.Length < value.Length)
		{
			num = internal_index_of(value, old_value, num + old_value.Length);
			if (num == -1)
			{
				break;
			}
			g_finds.Add(num);
		}
		int num2 = old_value.Length - new_value.Length;
		int num3 = ((num2 <= 0) ? (value.Length + g_finds.Count * -num2) : (value.Length - g_finds.Count * num2));
		zstring zstring2 = get(num3);
		fixed (char* ptr = value)
		{
			fixed (char* value2 = zstring2._value)
			{
				int num4 = 0;
				int num5 = 0;
				int num6 = 0;
				while (num4 < num3)
				{
					if (num5 == g_finds.Count || g_finds.get_Item(num5) != num6)
					{
						value2[num4++] = ptr[num6++];
						continue;
					}
					for (int i = 0; i < new_value.Length; i++)
					{
						value2[num4 + i] = new_value.get_Chars(i);
					}
					num5++;
					num4 += new_value.Length;
					num6 += old_value.Length;
				}
			}
		}
		return zstring2;
	}

	private unsafe static zstring internal_insert(string value, char to_insert, int start, int count)
	{
		if (start < 0 || start >= value.Length)
		{
			throw new ArgumentOutOfRangeException("start=" + start + " Length=" + value.Length);
		}
		if (count < 0)
		{
			throw new ArgumentOutOfRangeException("count=" + count);
		}
		if (count == 0)
		{
			return get(value);
		}
		int num = value.Length + count;
		zstring zstring2 = get(num);
		fixed (char* ptr = value)
		{
			fixed (char* value2 = zstring2._value)
			{
				int i = 0;
				int num2 = 0;
				for (; i < num; i++)
				{
					if (i >= start && i < start + count)
					{
						value2[i] = to_insert;
					}
					else
					{
						value2[i] = ptr[num2++];
					}
				}
			}
		}
		return zstring2;
	}

	private static zstring internal_insert(string input, string to_insert, int start)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		if (to_insert == null)
		{
			throw new ArgumentNullException("to_insert");
		}
		if (start < 0 || start >= input.Length)
		{
			throw new ArgumentOutOfRangeException("start=" + start + " Length=" + input.Length);
		}
		if (to_insert.Length == 0)
		{
			return get(input);
		}
		zstring zstring2 = get(input.Length + to_insert.Length);
		internal_insert(zstring2, input, to_insert, start);
		return zstring2;
	}

	private unsafe static zstring internal_concat(string s1, string s2)
	{
		zstring zstring2 = get(s1.Length + s2.Length);
		fixed (char* value = zstring2._value)
		{
			fixed (char* src = s1)
			{
				fixed (char* src2 = s2)
				{
					memcpy(value, src, s1.Length, 0);
					memcpy(value, src2, s2.Length, s1.Length);
				}
			}
		}
		return zstring2;
	}

	private unsafe static void internal_insert(string dst, string src, string to_insert, int start)
	{
		fixed (char* ptr = src)
		{
			fixed (char* ptr2 = dst)
			{
				fixed (char* ptr3 = to_insert)
				{
					int i = 0;
					int num = 0;
					int num2 = 0;
					for (; i < dst.Length; i++)
					{
						if (i >= start && i < start + to_insert.Length)
						{
							ptr2[i] = ptr3[num2++];
						}
						else
						{
							ptr2[i] = ptr[num++];
						}
					}
				}
			}
		}
	}

	private unsafe static void longcpy(char* dst, long value, int start, int count)
	{
		int num = start + count - 1;
		while (num >= start)
		{
			dst[num] = (char)(value % 10 + 48);
			num--;
			value /= 10;
		}
	}

	private unsafe static void intcpy(char* dst, int value, int start, int count)
	{
		int num = start + count - 1;
		while (num >= start)
		{
			dst[num] = (char)(value % 10 + 48);
			num--;
			value /= 10;
		}
	}

	private unsafe static void _memcpy4(byte* dest, byte* src, int size)
	{
		while (size >= 16)
		{
			*(int*)dest = *(int*)src;
			((int*)dest)[1] = ((int*)src)[1];
			((int*)dest)[2] = ((int*)src)[2];
			((int*)dest)[3] = ((int*)src)[3];
			dest += 16;
			src += 16;
			size -= 16;
		}
		while (size >= 4)
		{
			*(int*)dest = *(int*)src;
			dest += 4;
			src += 4;
			size -= 4;
		}
		while (size > 0)
		{
			*dest = *src;
			dest++;
			src++;
			size--;
		}
	}

	private unsafe static void _memcpy2(byte* dest, byte* src, int size)
	{
		while (size >= 8)
		{
			*(short*)dest = *(short*)src;
			((short*)dest)[1] = ((short*)src)[1];
			((short*)dest)[2] = ((short*)src)[2];
			((short*)dest)[3] = ((short*)src)[3];
			dest += 8;
			src += 8;
			size -= 8;
		}
		while (size >= 2)
		{
			*(short*)dest = *(short*)src;
			dest += 2;
			src += 2;
			size -= 2;
		}
		if (size > 0)
		{
			*dest = *src;
		}
	}

	private unsafe static void memcpy(char* dest, char* src, int count)
	{
		byteCopy((byte*)dest, (byte*)src, count * m_charLen);
	}

	private unsafe static void byteCopy(byte* dest, byte* src, int byteCount)
	{
		if (byteCount >= 128)
		{
			if (byteCount >= 2048)
			{
				while (byteCount >= 8192)
				{
					*(Byte8192*)dest = *(Byte8192*)src;
					dest += 8192;
					src += 8192;
					byteCount -= 8192;
				}
				if (byteCount >= 4096)
				{
					*(Byte4096*)dest = *(Byte4096*)src;
					dest += 4096;
					src += 4096;
					byteCount -= 4096;
				}
				if (byteCount >= 2048)
				{
					*(Byte2048*)dest = *(Byte2048*)src;
					dest += 2048;
					src += 2048;
					byteCount -= 2048;
				}
			}
			if (byteCount >= 1024)
			{
				*(Byte1024*)dest = *(Byte1024*)src;
				dest += 1024;
				src += 1024;
				byteCount -= 1024;
			}
			if (byteCount >= 512)
			{
				*(Byte512*)dest = *(Byte512*)src;
				dest += 512;
				src += 512;
				byteCount -= 512;
			}
			if (byteCount >= 256)
			{
				*(Byte256*)dest = *(Byte256*)src;
				dest += 256;
				src += 256;
				byteCount -= 256;
			}
			if (byteCount >= 128)
			{
				*(Byte128*)dest = *(Byte128*)src;
				dest += 128;
				src += 128;
				byteCount -= 128;
			}
		}
		if (byteCount >= 64)
		{
			*(Byte64*)dest = *(Byte64*)src;
			dest += 64;
			src += 64;
			byteCount -= 64;
		}
		if (byteCount >= 32)
		{
			*(Byte32*)dest = *(Byte32*)src;
			dest += 32;
			src += 32;
			byteCount -= 32;
		}
		if (byteCount >= 16)
		{
			*(Byte16*)dest = *(Byte16*)src;
			dest += 16;
			src += 16;
			byteCount -= 16;
		}
		if (byteCount >= 8)
		{
			*(Byte8*)dest = *(Byte8*)src;
			dest += 8;
			src += 8;
			byteCount -= 8;
		}
		if (byteCount >= 4)
		{
			*(Byte4*)dest = *(Byte4*)src;
			dest += 4;
			src += 4;
			byteCount -= 4;
		}
		if (byteCount >= 2)
		{
			*(Byte2*)dest = *(Byte2*)src;
			dest += 2;
			src += 2;
			byteCount -= 2;
		}
		if (byteCount >= 1)
		{
			*(Byte1*)dest = *(Byte1*)src;
			dest++;
			src++;
			byteCount--;
		}
	}

	private unsafe static void memcpy(string dst, char src)
	{
		fixed (char* ptr = dst)
		{
			int length = dst.Length;
			for (int i = 0; i < length; i++)
			{
				ptr[i] = src;
			}
		}
	}

	private unsafe static void memcpy(string dst, char src, int index)
	{
		fixed (char* ptr = dst)
		{
			ptr[index] = src;
		}
	}

	private unsafe static void memcpy(string dst, string src)
	{
		if (dst.Length != src.Length)
		{
			throw new InvalidOperationException("两个字符串参数长度不一致。");
		}
		fixed (char* dest = dst)
		{
			fixed (char* src2 = src)
			{
				memcpy(dest, src2, dst.Length);
			}
		}
	}

	private unsafe static void memcpy(char* dst, char* src, int length, int src_offset)
	{
		memcpy(dst + src_offset, src, length);
	}

	private unsafe static void memcpy(string dst, string src, int length, int src_offset)
	{
		fixed (char* ptr = dst)
		{
			fixed (char* src2 = src)
			{
				memcpy(ptr + src_offset, src2, length);
			}
		}
	}

	public static void Initialize(int cache_capacity, int stack_capacity, int block_capacity, int intern_capacity, int open_capacity, int shallowCache_capacity)
	{
		g_cache = new Queue<zstring>[cache_capacity];
		g_secCache = new Dictionary<int, Queue<zstring>>(cache_capacity);
		g_blocks = new Stack<zstring_block>(block_capacity);
		g_intern_table = new Dictionary<int, string>(intern_capacity);
		g_open_blocks = new Stack<zstring_block>(open_capacity);
		g_shallowCache = new Stack<zstring>(shallowCache_capacity);
		for (int i = 0; i < cache_capacity; i++)
		{
			Queue<zstring> val = new Queue<zstring>(stack_capacity);
			for (int j = 0; j < stack_capacity; j++)
			{
				val.Enqueue(new zstring(i));
			}
			g_cache[i] = val;
		}
		for (int k = 0; k < block_capacity; k++)
		{
			zstring_block zstring_block2 = new zstring_block(block_capacity * 2);
			g_blocks.Push(zstring_block2);
		}
		for (int l = 0; l < shallowCache_capacity; l++)
		{
			g_shallowCache.Push(new zstring(null, shallow: true));
		}
	}

	public static IDisposable Block()
	{
		if (g_blocks.Count == 0)
		{
			g_current_block = new zstring_block(64);
		}
		else
		{
			g_current_block = g_blocks.Pop();
		}
		g_open_blocks.Push(g_current_block);
		return g_current_block.begin();
	}

	public string Intern()
	{
		return __intern(_value);
	}

	public static string Intern(string value)
	{
		return __intern(value);
	}

	public static void Intern(string[] values)
	{
		for (int i = 0; i < values.Length; i++)
		{
			__intern(values[i]);
		}
	}

	public override int GetHashCode()
	{
		return _value.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return (object)this == null;
		}
		zstring zstring2 = obj as zstring;
		if (zstring2 != null)
		{
			return zstring2._value == _value;
		}
		if (obj is string text)
		{
			return text == _value;
		}
		return false;
	}

	public override string ToString()
	{
		return _value;
	}

	public static implicit operator zstring(bool value)
	{
		return get(value ? "True" : "False");
	}

	public unsafe static implicit operator zstring(long value)
	{
		bool flag = value < 0;
		value = Math.Abs(value);
		int num = get_digit_count(value);
		zstring zstring2;
		if (flag)
		{
			zstring2 = get(num + 1);
			fixed (char* value2 = zstring2._value)
			{
				*value2 = '-';
				longcpy(value2, value, 1, num);
			}
		}
		else
		{
			zstring2 = get(num);
			fixed (char* value3 = zstring2._value)
			{
				longcpy(value3, value, 0, num);
			}
		}
		return zstring2;
	}

	public unsafe static implicit operator zstring(int value)
	{
		bool flag = value < 0;
		value = Math.Abs(value);
		int num = get_digit_count(value);
		zstring zstring2;
		if (flag)
		{
			zstring2 = get(num + 1);
			fixed (char* value2 = zstring2._value)
			{
				*value2 = '-';
				intcpy(value2, value, 1, num);
			}
		}
		else
		{
			zstring2 = get(num);
			fixed (char* value3 = zstring2._value)
			{
				intcpy(value3, value, 0, num);
			}
		}
		return zstring2;
	}

	public unsafe static implicit operator zstring(float value)
	{
		bool flag = value < 0f;
		if (flag)
		{
			value = 0f - value;
		}
		long num = (long)Math.Pow(10.0, DecimalAccuracy);
		long num2 = (long)(value * (float)num);
		int value2 = (int)(num2 / num);
		int value3 = (int)(num2 % num);
		int num3 = get_digit_count(value2);
		int num4 = get_digit_count(value3);
		int num5 = num3 + (int)DecimalAccuracy + 1;
		zstring zstring2;
		if (flag)
		{
			zstring2 = get(num5 + 1);
			fixed (char* value4 = zstring2._value)
			{
				*value4 = '-';
				intcpy(value4, value2, 1, num3);
				(value4 + num3)[1] = '.';
				int num6 = (int)DecimalAccuracy - num4;
				for (int i = 0; i < num6; i++)
				{
					(value4 + num3 + i)[1] = '0';
				}
				intcpy(value4, value3, num3 + 2 + num6, num4);
			}
		}
		else
		{
			zstring2 = get(num5);
			fixed (char* value5 = zstring2._value)
			{
				intcpy(value5, value2, 0, num3);
				value5[num3] = '.';
				int num7 = (int)DecimalAccuracy - num4;
				for (int j = 0; j < num7; j++)
				{
					(value5 + num3 + j)[1] = '0';
				}
				intcpy(value5, value3, num3 + 1 + num7, num4);
			}
		}
		return zstring2;
	}

	public static implicit operator zstring(string value)
	{
		return getShallow(value);
	}

	public static zstring shallow(string value)
	{
		return getShallow(value);
	}

	public static implicit operator string(zstring value)
	{
		return value._value;
	}

	public static zstring operator +(zstring left, zstring right)
	{
		return internal_concat(left, right);
	}

	public static bool operator ==(zstring left, zstring right)
	{
		if ((object)left == null)
		{
			return (object)right == null;
		}
		if ((object)right == null)
		{
			return false;
		}
		return left._value == right._value;
	}

	public static bool operator !=(zstring left, zstring right)
	{
		return !(left._value == right._value);
	}

	public unsafe zstring ToUpper()
	{
		zstring zstring2 = get(Length);
		fixed (char* value = _value)
		{
			fixed (char* value2 = zstring2._value)
			{
				for (int i = 0; i < _value.Length; i++)
				{
					char c = value[i];
					if (char.IsLower(c))
					{
						value2[i] = char.ToUpper(c);
					}
					else
					{
						value2[i] = value[i];
					}
				}
			}
		}
		return zstring2;
	}

	public unsafe zstring ToLower()
	{
		zstring zstring2 = get(Length);
		fixed (char* value = _value)
		{
			fixed (char* value2 = zstring2._value)
			{
				for (int i = 0; i < _value.Length; i++)
				{
					char c = value[i];
					if (char.IsUpper(c))
					{
						value2[i] = char.ToLower(c);
					}
					else
					{
						value2[i] = value[i];
					}
				}
			}
		}
		return zstring2;
	}

	public zstring Remove(int start)
	{
		return Remove(start, Length - start);
	}

	public zstring Remove(int start, int count)
	{
		return internal_remove(_value, start, count);
	}

	public zstring Insert(char value, int start, int count)
	{
		return internal_insert(_value, value, start, count);
	}

	public zstring Insert(string value, int start)
	{
		return internal_insert(_value, value, start);
	}

	public unsafe zstring Replace(char old_value, char new_value)
	{
		zstring zstring2 = get(Length);
		fixed (char* value = _value)
		{
			fixed (char* value2 = zstring2._value)
			{
				for (int i = 0; i < Length; i++)
				{
					value2[i] = ((value[i] == old_value) ? new_value : value[i]);
				}
			}
		}
		return zstring2;
	}

	public zstring Replace(string old_value, string new_value)
	{
		return internal_replace(_value, old_value, new_value);
	}

	public zstring Substring(int start)
	{
		return Substring(start, Length - start);
	}

	public unsafe zstring Substring(int start, int count)
	{
		if (start < 0 || start >= Length)
		{
			throw new ArgumentOutOfRangeException("start");
		}
		if (count > Length)
		{
			throw new ArgumentOutOfRangeException("count");
		}
		zstring zstring2 = get(count);
		fixed (char* value = _value)
		{
			fixed (char* value2 = zstring2._value)
			{
				memcpy(value2, value + start, count);
			}
		}
		return zstring2;
	}

	public bool Contains(string value)
	{
		return IndexOf(value) != -1;
	}

	public bool Contains(char value)
	{
		return IndexOf(value) != -1;
	}

	public int LastIndexOf(string value)
	{
		int num = -1;
		int num2 = -1;
		do
		{
			num = internal_index_of(_value, value, num + value.Length);
			num2 = num;
		}
		while (num != -1 && num + value.Length < _value.Length);
		return num2;
	}

	public int LastIndexOf(char value)
	{
		int num = -1;
		int num2 = -1;
		do
		{
			num = internal_index_of(_value, value, num + 1);
			num2 = num;
		}
		while (num != -1 && num + 1 < _value.Length);
		return num2;
	}

	public int IndexOf(char value)
	{
		return IndexOf(value, 0, Length);
	}

	public int IndexOf(char value, int start)
	{
		return internal_index_of(_value, value, start);
	}

	public int IndexOf(char value, int start, int count)
	{
		return internal_index_of(_value, value, start, count);
	}

	public int IndexOf(string value)
	{
		return IndexOf(value, 0, Length);
	}

	public int IndexOf(string value, int start)
	{
		return IndexOf(value, start, Length - start);
	}

	public int IndexOf(string value, int start, int count)
	{
		return internal_index_of(_value, value, start, count);
	}

	public unsafe bool EndsWith(string postfix)
	{
		if (postfix == null)
		{
			throw new ArgumentNullException("postfix");
		}
		if (Length < postfix.Length)
		{
			return false;
		}
		fixed (char* value = _value)
		{
			fixed (char* ptr = postfix)
			{
				int num = _value.Length - 1;
				for (int num2 = postfix.Length - 1; num2 >= 0; num2--)
				{
					if (value[num] != ptr[num2])
					{
						return false;
					}
					num--;
				}
			}
		}
		return true;
	}

	public unsafe bool StartsWith(string prefix)
	{
		if (prefix == null)
		{
			throw new ArgumentNullException("prefix");
		}
		if (Length < prefix.Length)
		{
			return false;
		}
		fixed (char* value = _value)
		{
			fixed (char* ptr = prefix)
			{
				for (int i = 0; i < prefix.Length; i++)
				{
					if (value[i] != ptr[i])
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	public static int GetCacheCount(int length)
	{
		getStackInCache(length, out var outStack);
		return outStack.Count;
	}

	public zstring Concat(zstring value)
	{
		return internal_concat(this, value);
	}

	public static zstring Concat(zstring s0, zstring s1)
	{
		return s0 + s1;
	}

	public static zstring Concat(zstring s0, zstring s1, zstring s2)
	{
		return s0 + s1 + s2;
	}

	public static zstring Concat(zstring s0, zstring s1, zstring s2, zstring s3)
	{
		return s0 + s1 + s2 + s3;
	}

	public static zstring Concat(zstring s0, zstring s1, zstring s2, zstring s3, zstring s4)
	{
		return s0 + s1 + s2 + s3 + s4;
	}

	public static zstring Concat(zstring s0, zstring s1, zstring s2, zstring s3, zstring s4, zstring s5)
	{
		return s0 + s1 + s2 + s3 + s4 + s5;
	}

	public static zstring Concat(zstring s0, zstring s1, zstring s2, zstring s3, zstring s4, zstring s5, zstring s6)
	{
		return s0 + s1 + s2 + s3 + s4 + s5 + s6;
	}

	public static zstring Concat(zstring s0, zstring s1, zstring s2, zstring s3, zstring s4, zstring s5, zstring s6, zstring s7)
	{
		return s0 + s1 + s2 + s3 + s4 + s5 + s6 + s7;
	}

	public static zstring Concat(zstring s0, zstring s1, zstring s2, zstring s3, zstring s4, zstring s5, zstring s6, zstring s7, zstring s8)
	{
		return s0 + s1 + s2 + s3 + s4 + s5 + s6 + s7 + s8;
	}

	public static zstring Concat(zstring s0, zstring s1, zstring s2, zstring s3, zstring s4, zstring s5, zstring s6, zstring s7, zstring s8, zstring s9)
	{
		return s0 + s1 + s2 + s3 + s4 + s5 + s6 + s7 + s8 + s9;
	}

	public static zstring Format(string input, zstring arg0, zstring arg1, zstring arg2, zstring arg3, zstring arg4, zstring arg5, zstring arg6, zstring arg7, zstring arg8, zstring arg9)
	{
		if (arg0 == null)
		{
			throw new ArgumentNullException("arg0");
		}
		if (arg1 == null)
		{
			throw new ArgumentNullException("arg1");
		}
		if (arg2 == null)
		{
			throw new ArgumentNullException("arg2");
		}
		if (arg3 == null)
		{
			throw new ArgumentNullException("arg3");
		}
		if (arg4 == null)
		{
			throw new ArgumentNullException("arg4");
		}
		if (arg5 == null)
		{
			throw new ArgumentNullException("arg5");
		}
		if (arg6 == null)
		{
			throw new ArgumentNullException("arg6");
		}
		if (arg7 == null)
		{
			throw new ArgumentNullException("arg7");
		}
		if (arg8 == null)
		{
			throw new ArgumentNullException("arg8");
		}
		if (arg9 == null)
		{
			throw new ArgumentNullException("arg9");
		}
		g_format_args[0] = arg0;
		g_format_args[1] = arg1;
		g_format_args[2] = arg2;
		g_format_args[3] = arg3;
		g_format_args[4] = arg4;
		g_format_args[5] = arg5;
		g_format_args[6] = arg6;
		g_format_args[7] = arg7;
		g_format_args[8] = arg8;
		g_format_args[9] = arg9;
		return internal_format(input, 10);
	}

	public static zstring Format(string input, zstring arg0, zstring arg1, zstring arg2, zstring arg3, zstring arg4, zstring arg5, zstring arg6, zstring arg7, zstring arg8)
	{
		if (arg0 == null)
		{
			throw new ArgumentNullException("arg0");
		}
		if (arg1 == null)
		{
			throw new ArgumentNullException("arg1");
		}
		if (arg2 == null)
		{
			throw new ArgumentNullException("arg2");
		}
		if (arg3 == null)
		{
			throw new ArgumentNullException("arg3");
		}
		if (arg4 == null)
		{
			throw new ArgumentNullException("arg4");
		}
		if (arg5 == null)
		{
			throw new ArgumentNullException("arg5");
		}
		if (arg6 == null)
		{
			throw new ArgumentNullException("arg6");
		}
		if (arg7 == null)
		{
			throw new ArgumentNullException("arg7");
		}
		if (arg8 == null)
		{
			throw new ArgumentNullException("arg8");
		}
		g_format_args[0] = arg0;
		g_format_args[1] = arg1;
		g_format_args[2] = arg2;
		g_format_args[3] = arg3;
		g_format_args[4] = arg4;
		g_format_args[5] = arg5;
		g_format_args[6] = arg6;
		g_format_args[7] = arg7;
		g_format_args[8] = arg8;
		return internal_format(input, 9);
	}

	public static zstring Format(string input, zstring arg0, zstring arg1, zstring arg2, zstring arg3, zstring arg4, zstring arg5, zstring arg6, zstring arg7)
	{
		if (arg0 == null)
		{
			throw new ArgumentNullException("arg0");
		}
		if (arg1 == null)
		{
			throw new ArgumentNullException("arg1");
		}
		if (arg2 == null)
		{
			throw new ArgumentNullException("arg2");
		}
		if (arg3 == null)
		{
			throw new ArgumentNullException("arg3");
		}
		if (arg4 == null)
		{
			throw new ArgumentNullException("arg4");
		}
		if (arg5 == null)
		{
			throw new ArgumentNullException("arg5");
		}
		if (arg6 == null)
		{
			throw new ArgumentNullException("arg6");
		}
		if (arg7 == null)
		{
			throw new ArgumentNullException("arg7");
		}
		g_format_args[0] = arg0;
		g_format_args[1] = arg1;
		g_format_args[2] = arg2;
		g_format_args[3] = arg3;
		g_format_args[4] = arg4;
		g_format_args[5] = arg5;
		g_format_args[6] = arg6;
		g_format_args[7] = arg7;
		return internal_format(input, 8);
	}

	public static zstring Format(string input, zstring arg0, zstring arg1, zstring arg2, zstring arg3, zstring arg4, zstring arg5, zstring arg6)
	{
		if (arg0 == null)
		{
			throw new ArgumentNullException("arg0");
		}
		if (arg1 == null)
		{
			throw new ArgumentNullException("arg1");
		}
		if (arg2 == null)
		{
			throw new ArgumentNullException("arg2");
		}
		if (arg3 == null)
		{
			throw new ArgumentNullException("arg3");
		}
		if (arg4 == null)
		{
			throw new ArgumentNullException("arg4");
		}
		if (arg5 == null)
		{
			throw new ArgumentNullException("arg5");
		}
		if (arg6 == null)
		{
			throw new ArgumentNullException("arg6");
		}
		g_format_args[0] = arg0;
		g_format_args[1] = arg1;
		g_format_args[2] = arg2;
		g_format_args[3] = arg3;
		g_format_args[4] = arg4;
		g_format_args[5] = arg5;
		g_format_args[6] = arg6;
		return internal_format(input, 7);
	}

	public static zstring Format(string input, zstring arg0, zstring arg1, zstring arg2, zstring arg3, zstring arg4, zstring arg5)
	{
		if (arg0 == null)
		{
			throw new ArgumentNullException("arg0");
		}
		if (arg1 == null)
		{
			throw new ArgumentNullException("arg1");
		}
		if (arg2 == null)
		{
			throw new ArgumentNullException("arg2");
		}
		if (arg3 == null)
		{
			throw new ArgumentNullException("arg3");
		}
		if (arg4 == null)
		{
			throw new ArgumentNullException("arg4");
		}
		if (arg5 == null)
		{
			throw new ArgumentNullException("arg5");
		}
		g_format_args[0] = arg0;
		g_format_args[1] = arg1;
		g_format_args[2] = arg2;
		g_format_args[3] = arg3;
		g_format_args[4] = arg4;
		g_format_args[5] = arg5;
		return internal_format(input, 6);
	}

	public static zstring Format(string input, zstring arg0, zstring arg1, zstring arg2, zstring arg3, zstring arg4)
	{
		if (arg0 == null)
		{
			throw new ArgumentNullException("arg0");
		}
		if (arg1 == null)
		{
			throw new ArgumentNullException("arg1");
		}
		if (arg2 == null)
		{
			throw new ArgumentNullException("arg2");
		}
		if (arg3 == null)
		{
			throw new ArgumentNullException("arg3");
		}
		if (arg4 == null)
		{
			throw new ArgumentNullException("arg4");
		}
		g_format_args[0] = arg0;
		g_format_args[1] = arg1;
		g_format_args[2] = arg2;
		g_format_args[3] = arg3;
		g_format_args[4] = arg4;
		return internal_format(input, 5);
	}

	public static zstring Format(string input, zstring arg0, zstring arg1, zstring arg2, zstring arg3)
	{
		if (arg0 == null)
		{
			throw new ArgumentNullException("arg0");
		}
		if (arg1 == null)
		{
			throw new ArgumentNullException("arg1");
		}
		if (arg2 == null)
		{
			throw new ArgumentNullException("arg2");
		}
		if (arg3 == null)
		{
			throw new ArgumentNullException("arg3");
		}
		g_format_args[0] = arg0;
		g_format_args[1] = arg1;
		g_format_args[2] = arg2;
		g_format_args[3] = arg3;
		return internal_format(input, 4);
	}

	public static zstring Format(string input, zstring arg0, zstring arg1, zstring arg2)
	{
		if (arg0 == null)
		{
			throw new ArgumentNullException("arg0");
		}
		if (arg1 == null)
		{
			throw new ArgumentNullException("arg1");
		}
		if (arg2 == null)
		{
			throw new ArgumentNullException("arg2");
		}
		g_format_args[0] = arg0;
		g_format_args[1] = arg1;
		g_format_args[2] = arg2;
		return internal_format(input, 3);
	}

	public static zstring Format(string input, zstring arg0, zstring arg1)
	{
		if (arg0 == null)
		{
			throw new ArgumentNullException("arg0");
		}
		if (arg1 == null)
		{
			throw new ArgumentNullException("arg1");
		}
		g_format_args[0] = arg0;
		g_format_args[1] = arg1;
		return internal_format(input, 2);
	}

	public static zstring Format(string input, zstring arg0)
	{
		if (arg0 == null)
		{
			throw new ArgumentNullException("arg0");
		}
		g_format_args[0] = arg0;
		return internal_format(input, 1);
	}

	public static zstring FloatToZstring(float value, uint DecimalAccuracy)
	{
		uint decimalAccuracy = zstring.DecimalAccuracy;
		zstring.DecimalAccuracy = DecimalAccuracy;
		zstring result = value;
		zstring.DecimalAccuracy = decimalAccuracy;
		return result;
	}

	public static bool IsNullOrEmpty(zstring str)
	{
		if (!(str == null))
		{
			return str.Length == 0;
		}
		return true;
	}

	public static bool IsPrefix(zstring str, string value)
	{
		return str.StartsWith(value);
	}

	public static bool isPostfix(zstring str, string postfix)
	{
		return str.EndsWith(postfix);
	}
}
