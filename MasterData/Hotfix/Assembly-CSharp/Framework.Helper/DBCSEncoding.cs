using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Framework.Helper;

public sealed class DBCSEncoding : Encoding
{
	private struct TupleCharAndUShortArray(char[] item1, ushort[] item2)
	{
		public char[] Item1 = item1;

		public ushort[] Item2 = item2;
	}

	private sealed class DBCSDecoder : Decoder
	{
		private DBCSEncoding _encoding;

		public byte pendingByte;

		public DBCSDecoder(DBCSEncoding encoding)
		{
			_encoding = encoding;
		}

		public override int GetCharCount(byte[] bytes, int index, int count)
		{
			return _encoding.GetCharCount(bytes, index, count, this);
		}

		public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex)
		{
			return _encoding.GetChars(bytes, byteIndex, byteCount, chars, charIndex, this);
		}
	}

	private const char LEAD_BYTE_CHAR = '\ufffe';

	private char[] _dbcsToUnicode;

	private ushort[] _unicodeToDbcs;

	private string _webName;

	private static Dictionary<string, TupleCharAndUShortArray> _cache;

	public override string WebName => _webName;

	static DBCSEncoding()
	{
		if (!BitConverter.IsLittleEndian)
		{
			throw new PlatformNotSupportedException("Not supported big endian platform.");
		}
		_cache = new Dictionary<string, TupleCharAndUShortArray>();
	}

	private DBCSEncoding()
	{
	}

	public static DBCSEncoding GetDBCSEncoding(string name, GetData func)
	{
		name = name.ToLower();
		DBCSEncoding dBCSEncoding = new DBCSEncoding();
		dBCSEncoding._webName = name;
		if (_cache.ContainsKey(name))
		{
			TupleCharAndUShortArray tupleCharAndUShortArray = _cache.get_Item(name);
			dBCSEncoding._dbcsToUnicode = tupleCharAndUShortArray.Item1;
			dBCSEncoding._unicodeToDbcs = tupleCharAndUShortArray.Item2;
			return dBCSEncoding;
		}
		char[] array = new char[65536];
		ushort[] array2 = new ushort[65536];
		using (Stream input = new MemoryStream(func(name)))
		{
			using BinaryReader binaryReader = new BinaryReader(input);
			for (int i = 0; i < 65535; i++)
			{
				ushort num = binaryReader.ReadUInt16();
				array2[i] = num;
			}
			for (int j = 0; j < 65535; j++)
			{
				ushort num2 = binaryReader.ReadUInt16();
				array[j] = (char)num2;
			}
		}
		_cache.set_Item(name, new TupleCharAndUShortArray(array, array2));
		dBCSEncoding._dbcsToUnicode = array;
		dBCSEncoding._unicodeToDbcs = array2;
		return dBCSEncoding;
	}

	public override int GetByteCount(char[] chars, int index, int count)
	{
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			char c = chars[index];
			if (_unicodeToDbcs[(uint)c] > 255)
			{
				num++;
			}
			index++;
			num++;
		}
		return num;
	}

	public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex)
	{
		int num = 0;
		for (int i = 0; i < charCount; i++)
		{
			char c = chars[charIndex];
			ushort num2 = _unicodeToDbcs[(uint)c];
			if (num2 == 0 && c != '\0')
			{
				bytes[byteIndex] = 63;
			}
			else if (num2 < 256)
			{
				bytes[byteIndex] = (byte)num2;
			}
			else
			{
				bytes[byteIndex] = (byte)((num2 >> 8) & 0xFF);
				byteIndex++;
				num++;
				bytes[byteIndex] = (byte)(num2 & 0xFF);
			}
			charIndex++;
			byteIndex++;
			num++;
		}
		return num;
	}

	public override int GetCharCount(byte[] bytes, int index, int count)
	{
		return GetCharCount(bytes, index, count, null);
	}

	private int GetCharCount(byte[] bytes, int index, int count, DBCSDecoder decoder)
	{
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			ushort num2 = 0;
			if (decoder != null && decoder.pendingByte != 0)
			{
				num2 = decoder.pendingByte;
				decoder.pendingByte = 0;
			}
			num2 = (ushort)((num2 << 8) | bytes[index]);
			if (_dbcsToUnicode[num2] == '\ufffe')
			{
				if (i < count - 1)
				{
					index++;
					i++;
				}
				else if (decoder != null)
				{
					decoder.pendingByte = bytes[index];
					return num;
				}
			}
			index++;
			num++;
		}
		return num;
	}

	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex)
	{
		return GetChars(bytes, byteIndex, byteCount, chars, charIndex, null);
	}

	private int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, DBCSDecoder decoder)
	{
		int num = 0;
		for (int i = 0; i < byteCount; i++)
		{
			ushort num2 = 0;
			if (decoder != null && decoder.pendingByte != 0)
			{
				num2 = decoder.pendingByte;
				decoder.pendingByte = 0;
			}
			num2 = (ushort)((num2 << 8) | bytes[byteIndex]);
			char c = _dbcsToUnicode[num2];
			if (c == '\ufffe')
			{
				if (i < byteCount - 1)
				{
					byteIndex++;
					i++;
					num2 = (ushort)((num2 << 8) | bytes[byteIndex]);
					c = _dbcsToUnicode[num2];
				}
				else
				{
					if (decoder != null)
					{
						decoder.pendingByte = bytes[byteIndex];
						return num;
					}
					c = '\0';
				}
			}
			if (c == '\0' && num2 != 0)
			{
				chars[charIndex] = '?';
			}
			else
			{
				chars[charIndex] = c;
			}
			byteIndex++;
			charIndex++;
			num++;
		}
		return num;
	}

	public override int GetMaxByteCount(int charCount)
	{
		if (charCount < 0)
		{
			throw new ArgumentOutOfRangeException("charCount");
		}
		long num = (long)(charCount + 1) * 2L;
		if (num > int.MaxValue)
		{
			throw new ArgumentOutOfRangeException("charCount");
		}
		return (int)num;
	}

	public override int GetMaxCharCount(int byteCount)
	{
		if (byteCount < 0)
		{
			throw new ArgumentOutOfRangeException("byteCount");
		}
		long num = byteCount + 3;
		if (num > int.MaxValue)
		{
			throw new ArgumentOutOfRangeException("byteCount");
		}
		return (int)num;
	}

	public override Decoder GetDecoder()
	{
		return new DBCSDecoder(this);
	}
}
