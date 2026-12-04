using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Text;

namespace IQIGame.Onigao.Framework.Serialization;

public sealed class ByteBuf : ICloneable, IEquatable<ByteBuf>
{
	private readonly Action<ByteBuf> _releaser;

	private const int MIN_CAPACITY = 16;

	public int ReaderIndex { get; set; }

	public int WriterIndex { get; set; }

	public int Capacity => Bytes.Length;

	public int Size => WriterIndex - ReaderIndex;

	public bool Empty => WriterIndex <= ReaderIndex;

	public bool NotEmpty => WriterIndex > ReaderIndex;

	public byte[] Bytes { get; private set; }

	public int Remaining => WriterIndex - ReaderIndex;

	public int NotCompactWritable => Capacity - WriterIndex;

	public static Func<ReadOnlyMemory<byte>, string> StringCacheFinder { get; set; }

	public ByteBuf()
	{
		Bytes = Array.Empty<byte>();
		ReaderIndex = (WriterIndex = 0);
	}

	public ByteBuf(int capacity)
	{
		Bytes = ((capacity > 0) ? new byte[capacity] : Array.Empty<byte>());
		ReaderIndex = 0;
		WriterIndex = 0;
	}

	public ByteBuf(byte[] bytes)
	{
		Bytes = bytes;
		ReaderIndex = 0;
		WriterIndex = Capacity;
	}

	public ByteBuf(byte[] bytes, int readIndex, int writeIndex)
	{
		Bytes = bytes;
		ReaderIndex = readIndex;
		WriterIndex = writeIndex;
	}

	public ByteBuf(int capacity, Action<ByteBuf> releaser)
		: this(capacity)
	{
		_releaser = releaser;
	}

	public static ByteBuf Wrap(byte[] bytes)
	{
		return new ByteBuf(bytes, 0, bytes.Length);
	}

	public void Replace(byte[] bytes)
	{
		Bytes = bytes;
		ReaderIndex = 0;
		WriterIndex = Capacity;
	}

	public void Replace(byte[] bytes, int beginPos, int endPos)
	{
		Bytes = bytes;
		ReaderIndex = beginPos;
		WriterIndex = endPos;
	}

	public void AddWriteIndex(int add)
	{
		WriterIndex += add;
	}

	public void AddReadIndex(int add)
	{
		ReaderIndex += add;
	}

	public byte[] CopyData()
	{
		int remaining = Remaining;
		if (remaining > 0)
		{
			byte[] array = new byte[remaining];
			Buffer.BlockCopy(Bytes, ReaderIndex, array, 0, remaining);
			return array;
		}
		return Array.Empty<byte>();
	}

	public void DiscardReadBytes()
	{
		WriterIndex -= ReaderIndex;
		Buffer.BlockCopy(Bytes, ReaderIndex, Bytes, 0, WriterIndex);
		ReaderIndex = 0;
	}

	public void WriteBytesWithoutSize(byte[] bs)
	{
		WriteBytesWithoutSize(bs, 0, bs.Length);
	}

	public void WriteBytesWithoutSize(byte[] bs, int offset, int len)
	{
		EnsureWrite(len);
		Buffer.BlockCopy(bs, offset, Bytes, WriterIndex, len);
		WriterIndex += len;
	}

	public void Clear()
	{
		int readerIndex = (WriterIndex = 0);
		ReaderIndex = readerIndex;
	}

	private static int PropSize(int initSize, int needSize)
	{
		for (int num = Math.Max(initSize, 16); num > 0; num <<= 1)
		{
			if (num >= needSize)
			{
				return num;
			}
		}
		throw new OutOfMemoryException($"Required buffer size {needSize} exceeds maximum.");
	}

	private void EnsureWrite0(int size)
	{
		int num = WriterIndex + size - ReaderIndex;
		if (num < Capacity)
		{
			WriterIndex -= ReaderIndex;
			Buffer.BlockCopy(Bytes, ReaderIndex, Bytes, 0, WriterIndex);
			ReaderIndex = 0;
		}
		else
		{
			byte[] array = new byte[PropSize(Capacity, num)];
			WriterIndex -= ReaderIndex;
			Buffer.BlockCopy(Bytes, ReaderIndex, array, 0, WriterIndex);
			ReaderIndex = 0;
			Bytes = array;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void EnsureWrite(int size)
	{
		if (WriterIndex + size > Capacity)
		{
			EnsureWrite0(size);
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void EnsureRead(int size)
	{
		if (size < 0 || (long)ReaderIndex + (long)size > WriterIndex)
		{
			throw new SerializationException();
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private bool CanRead(int size)
	{
		if (size >= 0)
		{
			return (long)ReaderIndex + (long)size <= WriterIndex;
		}
		return false;
	}

	public void Append(byte x)
	{
		EnsureWrite(1);
		Bytes[WriterIndex++] = x;
	}

	public void WriteBool(bool b)
	{
		EnsureWrite(1);
		Bytes[WriterIndex++] = (byte)(b ? 1u : 0u);
	}

	public bool ReadBool()
	{
		EnsureRead(1);
		return Bytes[ReaderIndex++] != 0;
	}

	public void WriteByte(byte x)
	{
		EnsureWrite(1);
		Bytes[WriterIndex++] = x;
	}

	public byte ReadByte()
	{
		EnsureRead(1);
		return Bytes[ReaderIndex++];
	}

	public void WriteShort(short x)
	{
		if (x >= 0)
		{
			if (x < 128)
			{
				EnsureWrite(1);
				Bytes[WriterIndex++] = (byte)x;
				return;
			}
			if (x < 16384)
			{
				EnsureWrite(2);
				Bytes[WriterIndex + 1] = (byte)x;
				Bytes[WriterIndex] = (byte)((x >> 8) | 0x80);
				WriterIndex += 2;
				return;
			}
		}
		EnsureWrite(3);
		Bytes[WriterIndex] = byte.MaxValue;
		Bytes[WriterIndex + 2] = (byte)x;
		Bytes[WriterIndex + 1] = (byte)(x >> 8);
		WriterIndex += 3;
	}

	public short ReadShort()
	{
		EnsureRead(1);
		int num = Bytes[ReaderIndex];
		if (num < 128)
		{
			ReaderIndex++;
			return (short)num;
		}
		if (num < 192)
		{
			EnsureRead(2);
			int num2 = ((num & 0x3F) << 8) | Bytes[ReaderIndex + 1];
			ReaderIndex += 2;
			return (short)num2;
		}
		if (num == 255)
		{
			EnsureRead(3);
			int num3 = (Bytes[ReaderIndex + 1] << 8) | Bytes[ReaderIndex + 2];
			ReaderIndex += 3;
			return (short)num3;
		}
		throw new SerializationException();
	}

	public short ReadFshort()
	{
		EnsureRead(2);
		short result = (short)((Bytes[ReaderIndex + 1] << 8) | Bytes[ReaderIndex]);
		ReaderIndex += 2;
		return result;
	}

	public void WriteFshort(short x)
	{
		EnsureWrite(2);
		Bytes[WriterIndex] = (byte)x;
		Bytes[WriterIndex + 1] = (byte)(x >> 8);
		WriterIndex += 2;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void WriteInt(int x)
	{
		WriteUint((uint)x);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int ReadInt()
	{
		return (int)ReadUint();
	}

	public void WriteUint(uint x)
	{
		if (x < 128)
		{
			EnsureWrite(1);
			Bytes[WriterIndex++] = (byte)x;
		}
		else if (x < 16384)
		{
			EnsureWrite(2);
			Bytes[WriterIndex + 1] = (byte)x;
			Bytes[WriterIndex] = (byte)((x >> 8) | 0x80);
			WriterIndex += 2;
		}
		else if (x < 2097152)
		{
			EnsureWrite(3);
			Bytes[WriterIndex + 2] = (byte)x;
			Bytes[WriterIndex + 1] = (byte)(x >> 8);
			Bytes[WriterIndex] = (byte)((x >> 16) | 0xC0);
			WriterIndex += 3;
		}
		else if (x < 268435456)
		{
			EnsureWrite(4);
			Bytes[WriterIndex + 3] = (byte)x;
			Bytes[WriterIndex + 2] = (byte)(x >> 8);
			Bytes[WriterIndex + 1] = (byte)(x >> 16);
			Bytes[WriterIndex] = (byte)((x >> 24) | 0xE0);
			WriterIndex += 4;
		}
		else
		{
			EnsureWrite(5);
			Bytes[WriterIndex] = 240;
			Bytes[WriterIndex + 4] = (byte)x;
			Bytes[WriterIndex + 3] = (byte)(x >> 8);
			Bytes[WriterIndex + 2] = (byte)(x >> 16);
			Bytes[WriterIndex + 1] = (byte)(x >> 24);
			WriterIndex += 5;
		}
	}

	public uint ReadUint()
	{
		EnsureRead(1);
		uint num = Bytes[ReaderIndex];
		if (num < 128)
		{
			ReaderIndex++;
			return num;
		}
		if (num < 192)
		{
			EnsureRead(2);
			uint result = ((num & 0x3F) << 8) | Bytes[ReaderIndex + 1];
			ReaderIndex += 2;
			return result;
		}
		if (num < 224)
		{
			EnsureRead(3);
			uint result2 = ((num & 0x1F) << 16) | (uint)(Bytes[ReaderIndex + 1] << 8) | Bytes[ReaderIndex + 2];
			ReaderIndex += 3;
			return result2;
		}
		if (num < 240)
		{
			EnsureRead(4);
			uint result3 = ((num & 0xF) << 24) | (uint)(Bytes[ReaderIndex + 1] << 16) | (uint)(Bytes[ReaderIndex + 2] << 8) | Bytes[ReaderIndex + 3];
			ReaderIndex += 4;
			return result3;
		}
		EnsureRead(5);
		int result4 = (Bytes[ReaderIndex + 1] << 24) | (Bytes[ReaderIndex + 2] << 16) | (Bytes[ReaderIndex + 3] << 8) | Bytes[ReaderIndex + 4];
		ReaderIndex += 5;
		return (uint)result4;
	}

	public unsafe void WriteUint_Unsafe(uint x)
	{
		if (x < 128)
		{
			EnsureWrite(1);
			Bytes[WriterIndex++] = (byte)(x << 1);
		}
		else if (x < 16384)
		{
			EnsureWrite(2);
			fixed (byte* ptr = &Bytes[WriterIndex])
			{
				*(uint*)ptr = (x << 2) | 1;
			}
			WriterIndex += 2;
		}
		else if (x < 2097152)
		{
			EnsureWrite(3);
			fixed (byte* ptr = &Bytes[WriterIndex])
			{
				*(uint*)ptr = (x << 3) | 3;
			}
			WriterIndex += 3;
		}
		else if (x < 268435456)
		{
			EnsureWrite(4);
			fixed (byte* ptr = &Bytes[WriterIndex])
			{
				*(uint*)ptr = (x << 4) | 7;
			}
			WriterIndex += 4;
		}
		else
		{
			EnsureWrite(5);
			fixed (byte* ptr = &Bytes[WriterIndex])
			{
				*(uint*)ptr = (x << 5) | 0xF;
			}
			WriterIndex += 5;
		}
	}

	public unsafe uint ReadUint_Unsafe()
	{
		EnsureRead(1);
		uint num = Bytes[ReaderIndex];
		if ((num & 1) == 0)
		{
			ReaderIndex++;
			return num >> 1;
		}
		if ((num & 3) == 1)
		{
			EnsureRead(2);
			fixed (byte* ptr = &Bytes[ReaderIndex])
			{
				byte* uIntPtr = ptr;
				ReaderIndex += 2;
				return *(uint*)uIntPtr >> 2;
			}
		}
		if ((num & 7) == 3)
		{
			EnsureRead(3);
			fixed (byte* ptr = &Bytes[ReaderIndex])
			{
				byte* uIntPtr2 = ptr;
				ReaderIndex += 3;
				return *(uint*)uIntPtr2 >> 3;
			}
		}
		if ((num & 0xF) == 7)
		{
			EnsureRead(4);
			fixed (byte* ptr = &Bytes[ReaderIndex])
			{
				byte* uIntPtr3 = ptr;
				ReaderIndex += 4;
				return *(uint*)uIntPtr3 >> 4;
			}
		}
		EnsureRead(5);
		fixed (byte* ptr = &Bytes[ReaderIndex])
		{
			byte* uIntPtr4 = ptr;
			ReaderIndex += 5;
			return *(uint*)uIntPtr4 >> 5;
		}
	}

	public int ReadFint()
	{
		EnsureRead(4);
		int result = (Bytes[ReaderIndex + 3] << 24) | (Bytes[ReaderIndex + 2] << 16) | (Bytes[ReaderIndex + 1] << 8) | Bytes[ReaderIndex];
		ReaderIndex += 4;
		return result;
	}

	public void WriteFint(int x)
	{
		EnsureWrite(4);
		Bytes[WriterIndex] = (byte)x;
		Bytes[WriterIndex + 1] = (byte)(x >> 8);
		Bytes[WriterIndex + 2] = (byte)(x >> 16);
		Bytes[WriterIndex + 3] = (byte)(x >> 24);
		WriterIndex += 4;
	}

	public int ReadFint_Safe()
	{
		EnsureRead(4);
		int result = (Bytes[ReaderIndex + 3] << 24) | (Bytes[ReaderIndex + 2] << 16) | (Bytes[ReaderIndex + 1] << 8) | Bytes[ReaderIndex];
		ReaderIndex += 4;
		return result;
	}

	public void WriteFint_Safe(int x)
	{
		EnsureWrite(4);
		Bytes[WriterIndex] = (byte)x;
		Bytes[WriterIndex + 1] = (byte)(x >> 8);
		Bytes[WriterIndex + 2] = (byte)(x >> 16);
		Bytes[WriterIndex + 3] = (byte)(x >> 24);
		WriterIndex += 4;
	}

	public void WriteLong(long x)
	{
		WriteUlong((ulong)x);
	}

	public long ReadLong()
	{
		return (long)ReadUlong();
	}

	public void WriteNumberAsLong(double x)
	{
		WriteLong((long)x);
	}

	public double ReadLongAsNumber()
	{
		return ReadLong();
	}

	public void WriteUlong(ulong x)
	{
		if (x < 128)
		{
			EnsureWrite(1);
			Bytes[WriterIndex++] = (byte)x;
		}
		else if (x < 16384)
		{
			EnsureWrite(2);
			Bytes[WriterIndex + 1] = (byte)x;
			Bytes[WriterIndex] = (byte)((x >> 8) | 0x80);
			WriterIndex += 2;
		}
		else if (x < 2097152)
		{
			EnsureWrite(3);
			Bytes[WriterIndex + 2] = (byte)x;
			Bytes[WriterIndex + 1] = (byte)(x >> 8);
			Bytes[WriterIndex] = (byte)((x >> 16) | 0xC0);
			WriterIndex += 3;
		}
		else if (x < 268435456)
		{
			EnsureWrite(4);
			Bytes[WriterIndex + 3] = (byte)x;
			Bytes[WriterIndex + 2] = (byte)(x >> 8);
			Bytes[WriterIndex + 1] = (byte)(x >> 16);
			Bytes[WriterIndex] = (byte)((x >> 24) | 0xE0);
			WriterIndex += 4;
		}
		else if (x < 34359738368L)
		{
			EnsureWrite(5);
			Bytes[WriterIndex + 4] = (byte)x;
			Bytes[WriterIndex + 3] = (byte)(x >> 8);
			Bytes[WriterIndex + 2] = (byte)(x >> 16);
			Bytes[WriterIndex + 1] = (byte)(x >> 24);
			Bytes[WriterIndex] = (byte)((x >> 32) | 0xF0);
			WriterIndex += 5;
		}
		else if (x < 4398046511104L)
		{
			EnsureWrite(6);
			Bytes[WriterIndex + 5] = (byte)x;
			Bytes[WriterIndex + 4] = (byte)(x >> 8);
			Bytes[WriterIndex + 3] = (byte)(x >> 16);
			Bytes[WriterIndex + 2] = (byte)(x >> 24);
			Bytes[WriterIndex + 1] = (byte)(x >> 32);
			Bytes[WriterIndex] = (byte)((x >> 40) | 0xF8);
			WriterIndex += 6;
		}
		else if (x < 35184372088832L)
		{
			EnsureWrite(7);
			Bytes[WriterIndex + 6] = (byte)x;
			Bytes[WriterIndex + 5] = (byte)(x >> 8);
			Bytes[WriterIndex + 4] = (byte)(x >> 16);
			Bytes[WriterIndex + 3] = (byte)(x >> 24);
			Bytes[WriterIndex + 2] = (byte)(x >> 32);
			Bytes[WriterIndex + 1] = (byte)(x >> 40);
			Bytes[WriterIndex] = (byte)((x >> 48) | 0xFC);
			WriterIndex += 7;
		}
		else if (x < 72057594037927936L)
		{
			EnsureWrite(8);
			Bytes[WriterIndex + 7] = (byte)x;
			Bytes[WriterIndex + 6] = (byte)(x >> 8);
			Bytes[WriterIndex + 5] = (byte)(x >> 16);
			Bytes[WriterIndex + 4] = (byte)(x >> 24);
			Bytes[WriterIndex + 3] = (byte)(x >> 32);
			Bytes[WriterIndex + 2] = (byte)(x >> 40);
			Bytes[WriterIndex + 1] = (byte)(x >> 48);
			Bytes[WriterIndex] = 254;
			WriterIndex += 8;
		}
		else
		{
			EnsureWrite(9);
			Bytes[WriterIndex] = byte.MaxValue;
			Bytes[WriterIndex + 8] = (byte)x;
			Bytes[WriterIndex + 7] = (byte)(x >> 8);
			Bytes[WriterIndex + 6] = (byte)(x >> 16);
			Bytes[WriterIndex + 5] = (byte)(x >> 24);
			Bytes[WriterIndex + 4] = (byte)(x >> 32);
			Bytes[WriterIndex + 3] = (byte)(x >> 40);
			Bytes[WriterIndex + 2] = (byte)(x >> 48);
			Bytes[WriterIndex + 1] = (byte)(x >> 56);
			WriterIndex += 9;
		}
	}

	public ulong ReadUlong()
	{
		EnsureRead(1);
		uint num = Bytes[ReaderIndex];
		if (num < 128)
		{
			ReaderIndex++;
			return num;
		}
		if (num < 192)
		{
			EnsureRead(2);
			uint num2 = ((num & 0x3F) << 8) | Bytes[ReaderIndex + 1];
			ReaderIndex += 2;
			return num2;
		}
		if (num < 224)
		{
			EnsureRead(3);
			uint num3 = ((num & 0x1F) << 16) | (uint)(Bytes[ReaderIndex + 1] << 8) | Bytes[ReaderIndex + 2];
			ReaderIndex += 3;
			return num3;
		}
		if (num < 240)
		{
			EnsureRead(4);
			uint num4 = ((num & 0xF) << 24) | (uint)(Bytes[ReaderIndex + 1] << 16) | (uint)(Bytes[ReaderIndex + 2] << 8) | Bytes[ReaderIndex + 3];
			ReaderIndex += 4;
			return num4;
		}
		if (num < 248)
		{
			EnsureRead(5);
			uint num5 = (uint)((Bytes[ReaderIndex + 1] << 24) | (Bytes[ReaderIndex + 2] << 16) | (Bytes[ReaderIndex + 3] << 8) | Bytes[ReaderIndex + 4]);
			uint num6 = num & 7;
			ReaderIndex += 5;
			return ((ulong)num6 << 32) | num5;
		}
		if (num < 252)
		{
			EnsureRead(6);
			uint num7 = (uint)((Bytes[ReaderIndex + 2] << 24) | (Bytes[ReaderIndex + 3] << 16) | (Bytes[ReaderIndex + 4] << 8) | Bytes[ReaderIndex + 5]);
			uint num8 = ((num & 3) << 8) | Bytes[ReaderIndex + 1];
			ReaderIndex += 6;
			return ((ulong)num8 << 32) | num7;
		}
		if (num < 254)
		{
			EnsureRead(7);
			uint num9 = (uint)((Bytes[ReaderIndex + 3] << 24) | (Bytes[ReaderIndex + 4] << 16) | (Bytes[ReaderIndex + 5] << 8) | Bytes[ReaderIndex + 6]);
			uint num10 = ((num & 1) << 16) | (uint)(Bytes[ReaderIndex + 1] << 8) | Bytes[ReaderIndex + 2];
			ReaderIndex += 7;
			return ((ulong)num10 << 32) | num9;
		}
		if (num < 255)
		{
			EnsureRead(8);
			uint num11 = (uint)((Bytes[ReaderIndex + 4] << 24) | (Bytes[ReaderIndex + 5] << 16) | (Bytes[ReaderIndex + 6] << 8) | Bytes[ReaderIndex + 7]);
			int num12 = (Bytes[ReaderIndex + 1] << 16) | (Bytes[ReaderIndex + 2] << 8) | Bytes[ReaderIndex + 3];
			ReaderIndex += 8;
			return ((ulong)(uint)num12 << 32) | num11;
		}
		EnsureRead(9);
		uint num13 = (uint)((Bytes[ReaderIndex + 5] << 24) | (Bytes[ReaderIndex + 6] << 16) | (Bytes[ReaderIndex + 7] << 8) | Bytes[ReaderIndex + 8]);
		int num14 = (Bytes[ReaderIndex + 1] << 24) | (Bytes[ReaderIndex + 2] << 16) | (Bytes[ReaderIndex + 3] << 8) | Bytes[ReaderIndex + 4];
		ReaderIndex += 9;
		return ((ulong)(uint)num14 << 32) | num13;
	}

	public void WriteFlong(long x)
	{
		EnsureWrite(8);
		Bytes[WriterIndex] = (byte)x;
		Bytes[WriterIndex + 1] = (byte)(x >> 8);
		Bytes[WriterIndex + 2] = (byte)(x >> 16);
		Bytes[WriterIndex + 3] = (byte)(x >> 24);
		Bytes[WriterIndex + 4] = (byte)(x >> 32);
		Bytes[WriterIndex + 5] = (byte)(x >> 40);
		Bytes[WriterIndex + 6] = (byte)(x >> 48);
		Bytes[WriterIndex + 7] = (byte)(x >> 56);
		WriterIndex += 8;
	}

	public long ReadFlong()
	{
		EnsureRead(8);
		int num = (Bytes[ReaderIndex + 3] << 24) | (Bytes[ReaderIndex + 2] << 16) | (Bytes[ReaderIndex + 1] << 8) | Bytes[ReaderIndex];
		long result = ((long)((Bytes[ReaderIndex + 7] << 24) | (Bytes[ReaderIndex + 6] << 16) | (Bytes[ReaderIndex + 5] << 8) | Bytes[ReaderIndex + 4]) << 32) | num;
		ReaderIndex += 8;
		return result;
	}

	private unsafe static void Copy8(byte* dst, byte* src)
	{
		*dst = *src;
		dst[1] = src[1];
		dst[2] = src[2];
		dst[3] = src[3];
		dst[4] = src[4];
		dst[5] = src[5];
		dst[6] = src[6];
		dst[7] = src[7];
	}

	private unsafe static void Copy4(byte* dst, byte* src)
	{
		*dst = *src;
		dst[1] = src[1];
		dst[2] = src[2];
		dst[3] = src[3];
	}

	public unsafe void WriteFloat(float x)
	{
		EnsureWrite(4);
		fixed (byte* ptr = &Bytes[WriterIndex])
		{
			if ((long)ptr % 4L == 0L)
			{
				*(float*)ptr = x;
			}
			else
			{
				Copy4(ptr, (byte*)(&x));
			}
		}
		WriterIndex += 4;
	}

	public unsafe float ReadFloat()
	{
		EnsureRead(4);
		float result = default;
		fixed (byte* ptr = &Bytes[ReaderIndex])
		{
			if ((long)ptr % 4L == 0L)
			{
				result = *(float*)ptr;
			}
			else
			{
				*(int*)(&result) = *ptr | (ptr[1] << 8) | (ptr[2] << 16) | (ptr[3] << 24);
			}
		}
		ReaderIndex += 4;
		return result;
	}

	public unsafe void WriteDouble(double x)
	{
		EnsureWrite(8);
		fixed (byte* ptr = &Bytes[WriterIndex])
		{
			if ((long)ptr % 8L == 0L)
			{
				*(double*)ptr = x;
			}
			else
			{
				Copy8(ptr, (byte*)(&x));
			}
		}
		WriterIndex += 8;
	}

	public unsafe double ReadDouble()
	{
		EnsureRead(8);
		double result = default;
		fixed (byte* ptr = &Bytes[ReaderIndex])
		{
			if ((long)ptr % 8L == 0L)
			{
				result = *(double*)ptr;
			}
			else
			{
				int num = *ptr | (ptr[1] << 8) | (ptr[2] << 16) | (ptr[3] << 24);
				int num2 = ptr[4] | (ptr[5] << 8) | (ptr[6] << 16) | (ptr[7] << 24);
				*(long*)(&result) = ((long)num2 << 32) | (uint)num;
			}
		}
		ReaderIndex += 8;
		return result;
	}

	public void WriteSize(int n)
	{
		WriteUint((uint)n);
	}

	public int ReadSize()
	{
		uint num = ReadUint();
		if (num > int.MaxValue)
		{
			throw new SerializationException("size exceeds maximum");
		}
		return (int)num;
	}

	public void WriteSint(int x)
	{
		WriteUint((uint)EncodeZigZag(x, 32));
	}

	public int ReadSint()
	{
		return (int)DecodeZigZag(ReadUint());
	}

	public void WriteSlong(long x)
	{
		WriteUlong((ulong)EncodeZigZag(x, 64));
	}

	public long ReadSlong()
	{
		return DecodeZigZag(ReadUlong());
	}

	private static long EncodeZigZag(long value, int bitLength)
	{
		return (value << 1) ^ (value >> bitLength - 1);
	}

	private static long DecodeZigZag(ulong value)
	{
		if ((value & 1) == 1)
		{
			return -1L * (long)((value >> 1) + 1);
		}
		return (long)(value >> 1);
	}

	public void WriteString(string x)
	{
		int num = ((x != null) ? Encoding.UTF8.GetByteCount(x) : 0);
		WriteSize(num);
		if (num > 0)
		{
			EnsureWrite(num);
			Encoding.UTF8.GetBytes(x, 0, x.Length, Bytes, WriterIndex);
			WriterIndex += num;
		}
	}

	public string ReadString()
	{
		int num = ReadSize();
		if (num > 0)
		{
			EnsureRead(num);
			string result = ((StringCacheFinder != null) ? StringCacheFinder(new ReadOnlyMemory<byte>(Bytes, ReaderIndex, num)) : Encoding.UTF8.GetString(Bytes, ReaderIndex, num));
			ReaderIndex += num;
			return result;
		}
		return string.Empty;
	}

	public void WriteBytes(byte[] x)
	{
		int num = x?.Length ?? 0;
		WriteSize(num);
		if (num > 0)
		{
			EnsureWrite(num);
			x.CopyTo(Bytes, WriterIndex);
			WriterIndex += num;
		}
	}

	public byte[] ReadBytes()
	{
		int num = ReadSize();
		if (num > 0)
		{
			EnsureRead(num);
			byte[] array = new byte[num];
			Buffer.BlockCopy(Bytes, ReaderIndex, array, 0, num);
			ReaderIndex += num;
			return array;
		}
		return Array.Empty<byte>();
	}

	public void WriteComplex(Complex x)
	{
		WriteDouble(x.Real);
		WriteDouble(x.Imaginary);
	}

	public Complex ReadComplex()
	{
		double real = ReadDouble();
		double imaginary = ReadDouble();
		return new Complex(real, imaginary);
	}

	public void WriteVector2(Vector2 x)
	{
		WriteFloat(x.X);
		WriteFloat(x.Y);
	}

	public Vector2 ReadVector2()
	{
		float x = ReadFloat();
		float y = ReadFloat();
		return new Vector2(x, y);
	}

	public void WriteVector3(Vector3 x)
	{
		WriteFloat(x.X);
		WriteFloat(x.Y);
		WriteFloat(x.Z);
	}

	public Vector3 ReadVector3()
	{
		float x = ReadFloat();
		float y = ReadFloat();
		float z = ReadFloat();
		return new Vector3(x, y, z);
	}

	public void WriteVector4(Vector4 x)
	{
		WriteFloat(x.X);
		WriteFloat(x.Y);
		WriteFloat(x.Z);
		WriteFloat(x.W);
	}

	public Vector4 ReadVector4()
	{
		float x = ReadFloat();
		float y = ReadFloat();
		float z = ReadFloat();
		float w = ReadFloat();
		return new Vector4(x, y, z, w);
	}

	public void WriteQuaternion(Quaternion x)
	{
		WriteFloat(x.X);
		WriteFloat(x.Y);
		WriteFloat(x.Z);
		WriteFloat(x.W);
	}

	public Quaternion ReadQuaternion()
	{
		float x = ReadFloat();
		float y = ReadFloat();
		float z = ReadFloat();
		float w = ReadFloat();
		return new Quaternion(x, y, z, w);
	}

	public void WriteMatrix4x4(Matrix4x4 x)
	{
		WriteFloat(x.M11);
		WriteFloat(x.M12);
		WriteFloat(x.M13);
		WriteFloat(x.M14);
		WriteFloat(x.M21);
		WriteFloat(x.M22);
		WriteFloat(x.M23);
		WriteFloat(x.M24);
		WriteFloat(x.M31);
		WriteFloat(x.M32);
		WriteFloat(x.M33);
		WriteFloat(x.M34);
		WriteFloat(x.M41);
		WriteFloat(x.M42);
		WriteFloat(x.M43);
		WriteFloat(x.M44);
	}

	public Matrix4x4 ReadMatrix4x4()
	{
		float m = ReadFloat();
		float m2 = ReadFloat();
		float m3 = ReadFloat();
		float m4 = ReadFloat();
		float m5 = ReadFloat();
		float m6 = ReadFloat();
		float m7 = ReadFloat();
		float m8 = ReadFloat();
		float m9 = ReadFloat();
		float m10 = ReadFloat();
		float m11 = ReadFloat();
		float m12 = ReadFloat();
		float m13 = ReadFloat();
		float m14 = ReadFloat();
		float m15 = ReadFloat();
		float m16 = ReadFloat();
		return new Matrix4x4(m, m2, m3, m4, m5, m6, m7, m8, m9, m10, m11, m12, m13, m14, m15, m16);
	}

	public void WriteObjectWithFieldTag<T>(T obj)
	{
		if (!(obj is int x))
		{
			if (!(obj is long x2))
			{
				if (!(obj is string x3))
				{
					if (!(obj is bool b))
					{
						if (!(obj is short x4))
						{
							if (!(obj is float x5))
							{
								if (!(obj is double x6))
								{
									if (!(obj is byte x7))
									{
										if (!(obj is byte[] x8))
										{
											if (!(obj is Vector2 x9))
											{
												if (!(obj is Vector3 x10))
												{
													if (!(obj is Vector4 x11))
													{
														T val = obj;
														throw new SerializationException("unknown object:" + val);
													}
													WriteByte(20);
													WriteVector4(x11);
												}
												else
												{
													WriteByte(19);
													WriteVector3(x10);
												}
											}
											else
											{
												WriteByte(18);
												WriteVector2(x9);
											}
										}
										else
										{
											WriteByte(11);
											WriteBytes(x8);
										}
									}
									else
									{
										WriteByte(4);
										WriteByte(x7);
									}
								}
								else
								{
									WriteByte(10);
									WriteDouble(x6);
								}
							}
							else
							{
								WriteByte(9);
								WriteFloat(x5);
							}
						}
						else
						{
							WriteByte(5);
							WriteShort(x4);
						}
					}
					else
					{
						WriteByte(3);
						WriteBool(b);
					}
				}
				else
				{
					WriteByte(2);
					WriteString(x3);
				}
			}
			else
			{
				WriteByte(1);
				WriteLong(x2);
			}
		}
		else
		{
			WriteByte(0);
			WriteInt(x);
		}
	}

	public object ReadObjectWithFieldTag()
	{
		return ReadByte() switch
		{
			0 => (object)ReadInt(), 
			1 => ReadLong(), 
			2 => ReadString(), 
			3 => ReadBool(), 
			5 => ReadShort(), 
			9 => ReadFloat(), 
			10 => ReadDouble(), 
			4 => ReadByte(), 
			11 => ReadBytes(), 
			18 => ReadVector2(), 
			19 => ReadVector3(), 
			20 => ReadVector4(), 
			_ => throw new SerializationException("unknown support field tag"), 
		};
	}

	internal void SkipBytes()
	{
		int num = ReadSize();
		EnsureRead(num);
		ReaderIndex += num;
	}

	public void WriteByteBufWithSize(ByteBuf o)
	{
		int size = o.Size;
		if (size > 0)
		{
			WriteSize(size);
			WriteBytesWithoutSize(o.Bytes, o.ReaderIndex, size);
		}
		else
		{
			WriteByte(0);
		}
	}

	public void WriteByteBufWithoutSize(ByteBuf o)
	{
		int size = o.Size;
		if (size > 0)
		{
			WriteBytesWithoutSize(o.Bytes, o.ReaderIndex, size);
		}
	}

	public bool TryReadByte(out byte x)
	{
		if (CanRead(1))
		{
			x = Bytes[ReaderIndex++];
			return true;
		}
		x = 0;
		return false;
	}

	public EDeserializeError TryDeserializeInplaceByteBuf(int maxSize, ByteBuf inplaceTempBody)
	{
		int readerIndex = ReaderIndex;
		bool flag = false;
		try
		{
			int num = Bytes[ReaderIndex];
			int num2;
			if (num < 128)
			{
				ReaderIndex++;
				num2 = num;
			}
			else if (num < 192)
			{
				if (!CanRead(2))
				{
					return EDeserializeError.NOT_ENOUGH;
				}
				num2 = ((num & 0x3F) << 8) | Bytes[ReaderIndex + 1];
				ReaderIndex += 2;
			}
			else if (num < 224)
			{
				if (!CanRead(3))
				{
					return EDeserializeError.NOT_ENOUGH;
				}
				num2 = ((num & 0x1F) << 16) | (Bytes[ReaderIndex + 1] << 8) | Bytes[ReaderIndex + 2];
				ReaderIndex += 3;
			}
			else
			{
				if (num >= 240)
				{
					return EDeserializeError.EXCEED_SIZE;
				}
				if (!CanRead(4))
				{
					return EDeserializeError.NOT_ENOUGH;
				}
				num2 = ((num & 0xF) << 24) | (Bytes[ReaderIndex + 1] << 16) | (Bytes[ReaderIndex + 2] << 8) | Bytes[ReaderIndex + 3];
				ReaderIndex += 4;
			}
			if (num2 > maxSize)
			{
				return EDeserializeError.EXCEED_SIZE;
			}
			if (Remaining < num2)
			{
				return EDeserializeError.NOT_ENOUGH;
			}
			int readerIndex2 = ReaderIndex;
			ReaderIndex += num2;
			inplaceTempBody.Replace(Bytes, readerIndex2, ReaderIndex);
			flag = true;
		}
		finally
		{
			if (!flag)
			{
				ReaderIndex = readerIndex;
			}
		}
		return EDeserializeError.OK;
	}

	public void SkipUnknownField(int tagId)
	{
		switch (tagId & 0x1F)
		{
		case 3:
			ReadBool();
			break;
		case 4:
			ReadByte();
			break;
		case 5:
			ReadShort();
			break;
		case 6:
			ReadFshort();
			break;
		case 0:
			ReadInt();
			break;
		case 7:
			ReadFint();
			break;
		case 1:
			ReadLong();
			break;
		case 8:
			ReadFlong();
			break;
		case 9:
			ReadFloat();
			break;
		case 10:
			ReadDouble();
			break;
		case 18:
			ReadVector2();
			break;
		case 19:
			ReadVector3();
			break;
		case 20:
			ReadVector4();
			break;
		case 2:
		case 11:
		case 12:
		case 13:
		case 14:
		case 15:
		case 16:
			SkipBytes();
			break;
		case 21:
			if (ReadInt() != 0)
			{
				SkipBytes();
			}
			break;
		default:
			throw new SerializationException();
		}
	}

	public void WriteRawTag(byte b1)
	{
		EnsureWrite(1);
		Bytes[WriterIndex++] = b1;
	}

	public void WriteRawTag(byte b1, byte b2)
	{
		EnsureWrite(2);
		Bytes[WriterIndex] = b1;
		Bytes[WriterIndex + 1] = b2;
		WriterIndex += 2;
	}

	public void WriteRawTag(byte b1, byte b2, byte b3)
	{
		EnsureWrite(3);
		Bytes[WriterIndex] = b1;
		Bytes[WriterIndex + 1] = b2;
		Bytes[WriterIndex + 2] = b3;
		WriterIndex += 3;
	}

	public void BeginWriteSegment(out int oldSize)
	{
		oldSize = Size;
		EnsureWrite(1);
		WriterIndex++;
	}

	public void EndWriteSegment(int oldSize)
	{
		int num = ReaderIndex + oldSize;
		int num2 = WriterIndex - num - 1;
		if (num2 < 128)
		{
			Bytes[num] = (byte)num2;
			return;
		}
		if (num2 < 16384)
		{
			EnsureWrite(1);
			num = ReaderIndex + oldSize;
			Bytes[WriterIndex] = Bytes[num + 1];
			Bytes[num + 1] = (byte)num2;
			Bytes[num] = (byte)((num2 >> 8) | 0x80);
			WriterIndex++;
			return;
		}
		if (num2 < 2097152)
		{
			EnsureWrite(2);
			num = ReaderIndex + oldSize;
			Bytes[WriterIndex + 1] = Bytes[num + 2];
			Bytes[num + 2] = (byte)num2;
			Bytes[WriterIndex] = Bytes[num + 1];
			Bytes[num + 1] = (byte)(num2 >> 8);
			Bytes[num] = (byte)((num2 >> 16) | 0xC0);
			WriterIndex += 2;
			return;
		}
		if (num2 < 268435456)
		{
			EnsureWrite(3);
			num = ReaderIndex + oldSize;
			Bytes[WriterIndex + 2] = Bytes[num + 3];
			Bytes[num + 3] = (byte)num2;
			Bytes[WriterIndex + 1] = Bytes[num + 2];
			Bytes[num + 2] = (byte)(num2 >> 8);
			Bytes[WriterIndex] = Bytes[num + 1];
			Bytes[num + 1] = (byte)(num2 >> 16);
			Bytes[num] = (byte)((num2 >> 24) | 0xE0);
			WriterIndex += 3;
			return;
		}
		throw new SerializationException("exceed max segment size");
	}

	public void ReadSegment(out int startIndex, out int segmentSize)
	{
		EnsureRead(1);
		int num = Bytes[ReaderIndex++];
		startIndex = ReaderIndex;
		if (num < 128)
		{
			segmentSize = num;
			ReaderIndex += segmentSize;
		}
		else if (num < 192)
		{
			EnsureRead(1);
			segmentSize = ((num & 0x3F) << 8) | Bytes[ReaderIndex];
			int num2 = ReaderIndex + segmentSize;
			Bytes[ReaderIndex] = Bytes[num2];
			ReaderIndex += segmentSize + 1;
		}
		else if (num < 224)
		{
			EnsureRead(2);
			segmentSize = ((num & 0x1F) << 16) | (Bytes[ReaderIndex] << 8) | Bytes[ReaderIndex + 1];
			int num3 = ReaderIndex + segmentSize;
			Bytes[ReaderIndex] = Bytes[num3];
			Bytes[ReaderIndex + 1] = Bytes[num3 + 1];
			ReaderIndex += segmentSize + 2;
		}
		else
		{
			if (num >= 240)
			{
				throw new SerializationException("exceed max size");
			}
			EnsureRead(3);
			segmentSize = ((num & 0xF) << 24) | (Bytes[ReaderIndex] << 16) | (Bytes[ReaderIndex + 1] << 8) | Bytes[ReaderIndex + 2];
			int num4 = ReaderIndex + segmentSize;
			Bytes[ReaderIndex] = Bytes[num4];
			Bytes[ReaderIndex + 1] = Bytes[num4 + 1];
			Bytes[ReaderIndex + 2] = Bytes[num4 + 2];
			ReaderIndex += segmentSize + 3;
		}
		if (ReaderIndex > WriterIndex)
		{
			throw new SerializationException("segment data not enough");
		}
	}

	public void ReadSegment(ByteBuf buf)
	{
		ReadSegment(out var startIndex, out var segmentSize);
		buf.Bytes = Bytes;
		buf.ReaderIndex = startIndex;
		buf.WriterIndex = startIndex + segmentSize;
	}

	public void EnterSegment(out SegmentSaveState saveState)
	{
		ReadSegment(out var startIndex, out var segmentSize);
		saveState = new SegmentSaveState(ReaderIndex, WriterIndex);
		ReaderIndex = startIndex;
		WriterIndex = startIndex + segmentSize;
	}

	public void LeaveSegment(SegmentSaveState saveState)
	{
		ReaderIndex = saveState.ReaderIndex;
		WriterIndex = saveState.WriterIndex;
	}

	public override string ToString()
	{
		string[] array = new string[WriterIndex - ReaderIndex];
		for (int i = ReaderIndex; i < WriterIndex; i++)
		{
			array[i - ReaderIndex] = Bytes[i].ToString("X2");
		}
		return string.Join(".", array);
	}

	public override bool Equals(object obj)
	{
		if (obj is ByteBuf other)
		{
			return Equals(other);
		}
		return false;
	}

	public bool Equals(ByteBuf other)
	{
		if (other == null)
		{
			return false;
		}
		if (Size != other.Size)
		{
			return false;
		}
		int i = 0;
		for (int size = Size; i < size; i++)
		{
			if (Bytes[ReaderIndex + i] != other.Bytes[other.ReaderIndex + i])
			{
				return false;
			}
		}
		return true;
	}

	public object Clone()
	{
		return new ByteBuf(CopyData());
	}

	public static ByteBuf FromString(string value)
	{
		string[] array = value.Split(',');
		byte[] array2 = new byte[array.Length];
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i] = byte.Parse(array[i]);
		}
		return new ByteBuf(array2);
	}

	public override int GetHashCode()
	{
		int num = 17;
		for (int i = ReaderIndex; i < WriterIndex; i++)
		{
			num = num * 23 + Bytes[i];
		}
		return num;
	}

	public void Release()
	{
		_releaser?.Invoke(this);
	}
}
