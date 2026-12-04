using System;
using System.IO;
using System.Text;

namespace IQIGame.Onigao.Framework;

internal class SiByteBuffer : IDisposable
{
	public const int STR_OR_BYTES_MAX_LENGTH = 10240000;

	private byte[] _buf;

	private int _readIndex;

	private int _writeIndex;

	private int _capacity;

	public int ReaderIndex
	{
		get
		{
			return _readIndex;
		}
		set
		{
			if (value < 0 || value > _writeIndex)
			{
				throw new EndOfStreamException("SIO reader index exceeds the current input window.");
			}
			_readIndex = value;
		}
	}

	public int WriterIndex
	{
		get
		{
			return _writeIndex;
		}
		set
		{
			if (value >= 0)
			{
				_writeIndex = value;
			}
		}
	}

	public int ReadableBytes => _writeIndex - _readIndex;

	public int Capacity => _capacity;

	public int Size => _writeIndex;

	public byte[] Buf => _buf;

	private SiByteBuffer(int capacity)
	{
		_buf = new byte[capacity];
		_capacity = capacity;
		_readIndex = 0;
		_writeIndex = 0;
	}

	private SiByteBuffer(byte[] bytes)
	{
		Init(bytes, 0, bytes.Length);
	}

	private SiByteBuffer(byte[] bytes, int offset, int length)
	{
		Init(bytes, offset, length);
	}

	public void Init(byte[] bytes, int offset, int length)
	{
		if (bytes == null)
		{
			throw new ArgumentNullException("bytes");
		}
		if (offset < 0 || offset > bytes.Length)
		{
			throw new ArgumentOutOfRangeException("offset");
		}
		if (length < 0 || length > bytes.Length - offset)
		{
			throw new ArgumentOutOfRangeException("length");
		}
		_buf = bytes;
		_capacity = bytes.Length;
		_readIndex = offset;
		_writeIndex = length + offset;
	}

	public static SiByteBuffer Allocate(int capacity)
	{
		return new SiByteBuffer(capacity);
	}

	public static SiByteBuffer Wrap(byte[] bytes)
	{
		return new SiByteBuffer(bytes);
	}

	public static SiByteBuffer Wrap(byte[] bytes, int offset, int length)
	{
		return new SiByteBuffer(bytes, offset, length);
	}

	public bool HasRemaining()
	{
		return _readIndex < _writeIndex;
	}

	private int FixLength(int value)
	{
		if (value == 0)
		{
			return 1;
		}
		value--;
		value |= value >> 1;
		value |= value >> 2;
		value |= value >> 4;
		value |= value >> 8;
		value |= value >> 16;
		return value + 1;
	}

	public void EnsureWrite(int size)
	{
		FixSizeAndExpand(_writeIndex + size);
	}

	private void FixSizeAndExpand(int futureLen)
	{
		if (futureLen > _capacity)
		{
			int num = FixLength(_capacity) * 2;
			if (futureLen > num)
			{
				num = FixLength(futureLen) * 2;
			}
			byte[] array = new byte[num];
			Buffer.BlockCopy(_buf, 0, array, 0, _capacity);
			_buf = array;
			_capacity = num;
		}
	}

	private void WriteBytes(byte[] bytes, int offset, int len)
	{
		if (len >= 0)
		{
			int num = _writeIndex + len;
			FixSizeAndExpand(num);
			Buffer.BlockCopy(bytes, offset, _buf, _writeIndex, len);
			_writeIndex = num;
		}
	}

	private void WriteBytes(Span<byte> bytes)
	{
		int length = bytes.Length;
		int num = _writeIndex + length;
		FixSizeAndExpand(num);
		bytes.CopyTo(_buf.AsSpan(_writeIndex, length));
		_writeIndex = num;
	}

	public void WriteByte(byte value)
	{
		int num = _writeIndex + 1;
		FixSizeAndExpand(num);
		_buf[_writeIndex] = value;
		_writeIndex = num;
	}

	private void SetByte(int index, byte value)
	{
		_buf[index] = value;
	}

	private byte[] Read(int len)
	{
		EnsureRead(len);
		byte[] array = new byte[len];
		Buffer.BlockCopy(_buf, _readIndex, array, 0, len);
		_readIndex += len;
		return array;
	}

	private void EnsureRead(int size)
	{
		if (size < 0 || _readIndex < 0 || size > _writeIndex - _readIndex)
		{
			throw new EndOfStreamException("SIO read exceeds the current input window.");
		}
	}

	public byte Read()
	{
		EnsureRead(1);
		return _buf[_readIndex++];
	}

	public byte[] ToByteArray()
	{
		byte[] array = new byte[_writeIndex];
		Buffer.BlockCopy(_buf, 0, array, 0, array.Length);
		return array;
	}

	public void Clear()
	{
		_readIndex = 0;
		_writeIndex = 0;
	}

	public void Dispose()
	{
		_buf = null;
		_readIndex = 0;
		_writeIndex = 0;
		_capacity = 0;
	}

	public int ReadInt()
	{
		return Read() | (Read() << 8) | (Read() << 16) | (Read() << 24);
	}

	public void WriteInt(int value)
	{
		EnsureWrite(4);
		_buf[_writeIndex++] = (byte)value;
		_buf[_writeIndex++] = (byte)(value >> 8);
		_buf[_writeIndex++] = (byte)(value >> 16);
		_buf[_writeIndex++] = (byte)(value >> 24);
	}

	public void SetInt(int index, int value)
	{
		int writeIndex = _writeIndex;
		_writeIndex = index;
		WriteInt(value);
		_writeIndex = writeIndex;
	}

	public uint ReadSize(byte identity)
	{
		switch (identity & 0xF)
		{
		case 0:
			return 0u;
		case 1:
			return Read();
		default:
		{
			uint num = 0u;
			if ((identity & 1) != 0)
			{
				num |= Read();
			}
			if ((identity & 2) != 0)
			{
				num |= (uint)(Read() << 8);
			}
			if ((identity & 4) != 0)
			{
				num |= (uint)(Read() << 16);
			}
			if ((identity & 8) != 0)
			{
				num |= (uint)(Read() << 24);
			}
			return num;
		}
		}
	}

	public void WriteSize(uint value, byte sign)
	{
		if (value == 0)
		{
			WriteByte(sign);
			return;
		}
		if (value < 255)
		{
			EnsureWrite(2);
			_buf[_writeIndex++] = (byte)(sign | 1);
			_buf[_writeIndex++] = (byte)value;
			return;
		}
		int writeIndex = _writeIndex;
		EnsureWrite(5);
		_writeIndex++;
		byte b = (byte)value;
		if (b != 0)
		{
			sign |= 1;
			_buf[_writeIndex++] = b;
		}
		b = (byte)(value >> 8);
		if (b != 0)
		{
			sign |= 2;
			_buf[_writeIndex++] = b;
		}
		b = (byte)(value >> 16);
		if (b != 0)
		{
			sign |= 4;
			_buf[_writeIndex++] = b;
		}
		b = (byte)(value >> 24);
		if (b != 0)
		{
			sign |= 8;
			_buf[_writeIndex++] = b;
		}
		_buf[writeIndex] = sign;
	}

	public sbyte Read_byte()
	{
		byte b = Read();
		if (b == 32)
		{
			return 0;
		}
		if ((byte)(b & 0xF0) != 32)
		{
			throw new Exception("cann't convert to byte");
		}
		return (sbyte)Read();
	}

	public byte Read_ubyte()
	{
		byte b = Read();
		if (b == 48)
		{
			return 0;
		}
		if ((byte)(b & 0xF0) != 48)
		{
			throw new Exception("cann't convert to ubyte");
		}
		return Read();
	}

	public bool Read_boolean()
	{
		byte b = Read();
		if ((byte)(b & 0xF0) != 16)
		{
			throw new Exception("cann't convert to boolean");
		}
		return (b & 1) != 0;
	}

	public short Read_short()
	{
		byte b = Read();
		if (b == 64)
		{
			return 0;
		}
		if ((byte)(b & 0xF0) != 64)
		{
			throw new Exception("cann't convert to short");
		}
		if ((b & 0xF) == 1)
		{
			return Read();
		}
		int num = 0;
		if ((b & 1) != 0)
		{
			num |= Read();
		}
		if ((b & 2) != 0)
		{
			num |= Read() << 8;
		}
		return (short)num;
	}

	public ushort Read_ushort()
	{
		byte b = Read();
		if (b == 80)
		{
			return 0;
		}
		if ((byte)(b & 0xF0) != 80)
		{
			throw new Exception("cann't convert to ushort");
		}
		if ((b & 0xF) == 1)
		{
			return Read();
		}
		int num = 0;
		if ((b & 1) != 0)
		{
			num |= Read();
		}
		if ((b & 2) != 0)
		{
			num |= Read() << 8;
		}
		return (ushort)num;
	}

	public int Read_int()
	{
		byte b = Read();
		if (b == 96)
		{
			return 0;
		}
		if ((byte)(b & 0xF0) != 96)
		{
			throw new Exception("cann't convert to int");
		}
		switch (b & 0xF)
		{
		case 1:
			return Read();
		case 3:
			return Read() | (Read() << 8);
		case 7:
			return Read() | (Read() << 8) | (Read() << 16);
		default:
		{
			int num = 0;
			if ((b & 1) != 0)
			{
				num |= Read();
			}
			if ((b & 2) != 0)
			{
				num |= Read() << 8;
			}
			if ((b & 4) != 0)
			{
				num |= Read() << 16;
			}
			if ((b & 8) != 0)
			{
				num |= Read() << 24;
			}
			return num;
		}
		}
	}

	public uint Read_uint()
	{
		byte b = Read();
		if (b == 112)
		{
			return 0u;
		}
		if ((byte)(b & 0xF0) != 112)
		{
			throw new Exception("cann't convert to uint");
		}
		switch (b & 0xF)
		{
		case 1:
			return Read();
		case 3:
			return (uint)(Read() | (Read() << 8));
		case 7:
			return (uint)(Read() | (Read() << 8) | (Read() << 16));
		default:
		{
			uint num = 0u;
			if ((b & 1) != 0)
			{
				num |= Read();
			}
			if ((b & 2) != 0)
			{
				num |= (uint)(Read() << 8);
			}
			if ((b & 4) != 0)
			{
				num |= (uint)(Read() << 16);
			}
			if ((b & 8) != 0)
			{
				num |= (uint)(Read() << 24);
			}
			return num;
		}
		}
	}

	public long Read_long()
	{
		byte b = Read();
		if (b == 160)
		{
			return 0L;
		}
		if ((byte)(b & 0xF0) != 160)
		{
			throw new Exception("cann't convert to long");
		}
		int num = b & 0xF;
		long num2 = 0L;
		for (int i = 0; i < num; i++)
		{
			num2 |= (long)((ulong)Read() << i * 8);
		}
		return num2;
	}

	public unsafe float Read_float()
	{
		byte b = Read();
		if (b == 128)
		{
			return 0f;
		}
		if ((byte)(b & 0xF0) != 128)
		{
			throw new Exception("cann't convert to float");
		}
		int num = 0;
		if ((b & 1) != 0)
		{
			num |= Read();
		}
		if ((b & 2) != 0)
		{
			num |= Read() << 8;
		}
		if ((b & 4) != 0)
		{
			num |= Read() << 16;
		}
		if ((b & 8) != 0)
		{
			num |= Read() << 24;
		}
		return *(float*)(&num);
	}

	public unsafe double Read_double()
	{
		byte b = Read();
		if (b == 144)
		{
			return 0.0;
		}
		if ((byte)(b & 0xF0) != 144)
		{
			throw new Exception("cann't convert to double");
		}
		long num = 0L;
		int num2 = b & 0xF;
		for (int i = 0; i < num2; i++)
		{
			num |= (long)((ulong)Read() << (7 - i) * 8);
		}
		return *(double*)(&num);
	}

	public string Read_string()
	{
		byte b = Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 176)
		{
			throw new Exception("cann't convert to string");
		}
		int num = (int)ReadSize(b);
		if (num > 0)
		{
			if (num > 10240000)
			{
				throw new Exception("length to big");
			}
			EnsureRead(num);
			string result = Encoding.UTF8.GetString(_buf, _readIndex, num);
			_readIndex += num;
			return result;
		}
		if (num == 0)
		{
			return "";
		}
		throw new Exception("string length less than 0");
	}

	public byte[] Read_bytes()
	{
		byte b = Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 192)
		{
			throw new Exception("cann't convert to bytes");
		}
		int num = (int)ReadSize(b);
		if (num > 0)
		{
			if (num > 10240000)
			{
				throw new Exception("length to big");
			}
			return Read(num);
		}
		if (num == 0)
		{
			return Array.Empty<byte>();
		}
		throw new Exception("string length less than 0");
	}

	public Span<byte> Read_bytes_span()
	{
		byte b = Read();
		if (b == 0)
		{
			return null;
		}
		if ((byte)(b & 0xF0) != 192)
		{
			throw new Exception("cann't convert to bytes");
		}
		int num = (int)ReadSize(b);
		if (num > 0)
		{
			if (num > 10240000)
			{
				throw new Exception("length to big");
			}
			EnsureRead(num);
			Span<byte> result = new Span<byte>(_buf, _readIndex, num);
			_readIndex += num;
			return result;
		}
		if (num == 0)
		{
			return Array.Empty<byte>();
		}
		throw new Exception("string length less than 0");
	}

	public void Write_ubyte(byte value)
	{
		if (value == 0)
		{
			WriteByte(48);
			return;
		}
		EnsureWrite(2);
		_buf[_writeIndex++] = 49;
		_buf[_writeIndex++] = value;
	}

	public void Write_short(short value)
	{
		if (value == 0)
		{
			WriteByte(64);
			return;
		}
		if (value < 255 && value > 0)
		{
			EnsureWrite(2);
			_buf[_writeIndex++] = 65;
			_buf[_writeIndex++] = (byte)value;
			return;
		}
		byte b = 64;
		int writeIndex = _writeIndex;
		EnsureWrite(3);
		_writeIndex++;
		byte b2 = (byte)value;
		if (b2 != 0)
		{
			b |= 1;
			_buf[_writeIndex++] = b2;
		}
		b2 = (byte)(value >> 8);
		if (b2 != 0)
		{
			b |= 2;
			_buf[_writeIndex++] = b2;
		}
		_buf[writeIndex] = b;
	}

	public void Write_int(int value)
	{
		if (value == 0)
		{
			WriteByte(96);
			return;
		}
		if (value < 255 && value > 0)
		{
			EnsureWrite(2);
			_buf[_writeIndex++] = 97;
			_buf[_writeIndex++] = (byte)value;
			return;
		}
		byte b = 96;
		int writeIndex = _writeIndex;
		EnsureWrite(5);
		_writeIndex++;
		byte b2 = (byte)value;
		if (b2 != 0)
		{
			b |= 1;
			_buf[_writeIndex++] = b2;
		}
		b2 = (byte)(value >> 8);
		if (b2 != 0)
		{
			b |= 2;
			_buf[_writeIndex++] = b2;
		}
		b2 = (byte)(value >> 16);
		if (b2 != 0)
		{
			b |= 4;
			_buf[_writeIndex++] = b2;
		}
		b2 = (byte)(value >> 24);
		if (b2 != 0)
		{
			b |= 8;
			_buf[_writeIndex++] = b2;
		}
		_buf[writeIndex] = b;
	}

	public void Write_long(long value)
	{
		if (value == 0L)
		{
			WriteByte(160);
			return;
		}
		if (value < 255 && value > 0)
		{
			EnsureWrite(2);
			_buf[_writeIndex++] = 161;
			_buf[_writeIndex++] = (byte)value;
			return;
		}
		int writeIndex = _writeIndex;
		EnsureWrite(9);
		_writeIndex++;
		int num = 0;
		for (int i = 0; i < 8; i++)
		{
			byte b = (byte)(value >> i * 8);
			if (b != 0)
			{
				num = i + 1;
				_buf[_writeIndex + i] = b;
			}
			else
			{
				_buf[_writeIndex + i] = 0;
			}
		}
		_writeIndex += num;
		_buf[writeIndex] = (byte)(0xA0 | num);
	}

	public void Write_byte(sbyte value)
	{
		if (value == 0)
		{
			WriteByte(32);
			return;
		}
		EnsureWrite(2);
		_buf[_writeIndex++] = 33;
		_buf[_writeIndex++] = (byte)value;
	}

	public void Write_boolean(bool value)
	{
		if (value)
		{
			WriteByte(17);
		}
		else
		{
			WriteByte(16);
		}
	}

	public unsafe void Write_float(float d)
	{
		if (d == 0f)
		{
			WriteByte(128);
			return;
		}
		int num = *(int*)(&d);
		byte b = 128;
		int writeIndex = _writeIndex;
		EnsureWrite(5);
		_writeIndex++;
		byte b2 = (byte)num;
		if (b2 != 0)
		{
			b |= 1;
			_buf[_writeIndex++] = b2;
		}
		b2 = (byte)(num >> 8);
		if (b2 != 0)
		{
			b |= 2;
			_buf[_writeIndex++] = b2;
		}
		b2 = (byte)(num >> 16);
		if (b2 != 0)
		{
			b |= 4;
			_buf[_writeIndex++] = b2;
		}
		b2 = (byte)(num >> 24);
		if (b2 != 0)
		{
			b |= 8;
			_buf[_writeIndex++] = b2;
		}
		_buf[writeIndex] = b;
	}

	public unsafe void Write_double(double value)
	{
		if (value == 0.0)
		{
			WriteByte(144);
			return;
		}
		long num = *(long*)(&value);
		int writeIndex = _writeIndex;
		EnsureWrite(9);
		_writeIndex++;
		int num2 = 0;
		for (int i = 0; i < 8; i++)
		{
			byte b = (byte)(num >> (7 - i) * 8);
			if (b != 0)
			{
				num2 = i + 1;
				_buf[_writeIndex + i] = b;
			}
			else
			{
				_buf[_writeIndex + i] = 0;
			}
		}
		_writeIndex += num2;
		_buf[writeIndex] = (byte)(0x90 | num2);
	}

	public void Write_ushort(ushort value)
	{
		if (value == 0)
		{
			WriteByte(80);
			return;
		}
		if (value < 255)
		{
			EnsureWrite(2);
			_buf[_writeIndex++] = 81;
			_buf[_writeIndex++] = (byte)value;
			return;
		}
		byte b = 80;
		int writeIndex = _writeIndex;
		EnsureWrite(3);
		_writeIndex++;
		byte b2 = (byte)value;
		if (b2 != 0)
		{
			b |= 1;
			_buf[_writeIndex++] = b2;
		}
		b2 = (byte)(value >> 8);
		if (b2 != 0)
		{
			b |= 2;
			_buf[_writeIndex++] = b2;
		}
		_buf[writeIndex] = b;
	}

	public void Write_uint(uint value)
	{
		if (value == 0)
		{
			WriteByte(112);
			return;
		}
		if (value < 255)
		{
			EnsureWrite(2);
			_buf[_writeIndex++] = 113;
			_buf[_writeIndex++] = (byte)value;
			return;
		}
		byte b = 112;
		int writeIndex = _writeIndex;
		EnsureWrite(5);
		_writeIndex++;
		byte b2 = (byte)value;
		if (b2 != 0)
		{
			b |= 1;
			_buf[_writeIndex++] = b2;
		}
		b2 = (byte)(value >> 8);
		if (b2 != 0)
		{
			b |= 2;
			_buf[_writeIndex++] = b2;
		}
		b2 = (byte)(value >> 16);
		if (b2 != 0)
		{
			b |= 4;
			_buf[_writeIndex++] = b2;
		}
		b2 = (byte)(value >> 24);
		if (b2 != 0)
		{
			b |= 8;
			_buf[_writeIndex++] = b2;
		}
		_buf[writeIndex] = b;
	}

	public void Write_bytes(byte[] value)
	{
		if (value == null)
		{
			WriteByte(0);
			return;
		}
		int num = value.Length;
		if (num > 10240000)
		{
			throw new Exception("length to big");
		}
		WriteSize((uint)num, 192);
		WriteBytes(value, 0, num);
	}

	public void Write_bytes_span(Span<byte> value)
	{
		if (value == null)
		{
			WriteByte(0);
			return;
		}
		int length = value.Length;
		if (length > 10240000)
		{
			throw new Exception("length to big");
		}
		WriteSize((uint)length, 192);
		WriteBytes(value);
	}

	public void Write_string(string value)
	{
		if (value == null)
		{
			WriteByte(0);
			return;
		}
		if (value.Length == 0)
		{
			WriteSize(0u, 176);
			return;
		}
		int byteCount = Encoding.UTF8.GetByteCount(value);
		if (byteCount > 10240000)
		{
			throw new Exception("length to big");
		}
		WriteSize((uint)byteCount, 176);
		EnsureWrite(byteCount);
		Encoding.UTF8.GetBytes(value, 0, value.Length, Buf, WriterIndex);
		_writeIndex += byteCount;
	}

	public void WriteNull()
	{
		WriteByte(0);
	}
}
