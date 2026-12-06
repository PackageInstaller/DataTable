using System;
using System.Buffers;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;

namespace Google.Protobuf;

[SecuritySafeCritical]
internal static class ParsingPrimitives : Object
{
	private const int StackallocThreshold = 256;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int ParseLength(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state)
	{
		return (int)ParseRawVarint32(ref buffer, ref state);
	}

	public static uint ParseTag(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state)
	{
		if (state.hasNextTag)
		{
			state.lastTag = state.nextTag;
			state.hasNextTag = false;
			return state.lastTag;
		}
		if (state.bufferPos + 2 <= state.bufferSize)
		{
			int num = buffer.get_Item(state.bufferPos++);
			if (num < 128)
			{
				state.lastTag = (uint)num;
			}
			else
			{
				int num2 = num & 0x7F;
				if ((num = buffer.get_Item(state.bufferPos++)) < 128)
				{
					num2 |= num << 7;
					state.lastTag = (uint)num2;
				}
				else
				{
					state.bufferPos -= 2;
					state.lastTag = ParseRawVarint32(ref buffer, ref state);
				}
			}
		}
		else
		{
			if (SegmentedBufferHelper.IsAtEnd(ref buffer, ref state))
			{
				state.lastTag = 0u;
				return 0u;
			}
			state.lastTag = ParseRawVarint32(ref buffer, ref state);
		}
		if (WireFormat.GetTagFieldNumber(state.lastTag) == 0)
		{
			throw InvalidProtocolBufferException.InvalidTag();
		}
		return state.lastTag;
	}

	public static bool MaybeConsumeTag(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state, uint tag)
	{
		if (PeekTag(ref buffer, ref state) == tag)
		{
			state.hasNextTag = false;
			return true;
		}
		return false;
	}

	public static uint PeekTag(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state)
	{
		if (state.hasNextTag)
		{
			return state.nextTag;
		}
		uint lastTag = state.lastTag;
		state.nextTag = ParseTag(ref buffer, ref state);
		state.hasNextTag = true;
		state.lastTag = lastTag;
		return state.nextTag;
	}

	public static ulong ParseRawVarint64(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state)
	{
		if (state.bufferPos + 10 > state.bufferSize)
		{
			return ParseRawVarint64SlowPath(ref buffer, ref state);
		}
		ulong num = buffer.get_Item(state.bufferPos++);
		if (num < 128)
		{
			return num;
		}
		num &= 0x7F;
		int num2 = 7;
		do
		{
			byte b = buffer.get_Item(state.bufferPos++);
			num |= (ulong)((long)(b & 0x7F) << num2);
			if (b < 128)
			{
				return num;
			}
			num2 += 7;
		}
		while (num2 < 64);
		throw InvalidProtocolBufferException.MalformedVarint();
	}

	private static ulong ParseRawVarint64SlowPath(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state)
	{
		int num = 0;
		ulong num2 = 0uL;
		do
		{
			byte b = ReadRawByte(ref buffer, ref state);
			num2 |= (ulong)((long)(b & 0x7F) << num);
			if (b < 128)
			{
				return num2;
			}
			num += 7;
		}
		while (num < 64);
		throw InvalidProtocolBufferException.MalformedVarint();
	}

	public static uint ParseRawVarint32(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state)
	{
		if (state.bufferPos + 5 > state.bufferSize)
		{
			return ParseRawVarint32SlowPath(ref buffer, ref state);
		}
		int num = buffer.get_Item(state.bufferPos++);
		if (num < 128)
		{
			return (uint)num;
		}
		int num2 = num & 0x7F;
		if ((num = buffer.get_Item(state.bufferPos++)) < 128)
		{
			num2 |= num << 7;
		}
		else
		{
			num2 |= (num & 0x7F) << 7;
			if ((num = buffer.get_Item(state.bufferPos++)) < 128)
			{
				num2 |= num << 14;
			}
			else
			{
				num2 |= (num & 0x7F) << 14;
				if ((num = buffer.get_Item(state.bufferPos++)) < 128)
				{
					num2 |= num << 21;
				}
				else
				{
					num2 |= (num & 0x7F) << 21;
					num2 |= (num = buffer.get_Item(state.bufferPos++)) << 28;
					if (num >= 128)
					{
						for (int i = 0; i < 5; i++)
						{
							if (ReadRawByte(ref buffer, ref state) < 128)
							{
								return (uint)num2;
							}
						}
						throw InvalidProtocolBufferException.MalformedVarint();
					}
				}
			}
		}
		return (uint)num2;
	}

	private static uint ParseRawVarint32SlowPath(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state)
	{
		int num = ReadRawByte(ref buffer, ref state);
		if (num < 128)
		{
			return (uint)num;
		}
		int num2 = num & 0x7F;
		if ((num = ReadRawByte(ref buffer, ref state)) < 128)
		{
			num2 |= num << 7;
		}
		else
		{
			num2 |= (num & 0x7F) << 7;
			if ((num = ReadRawByte(ref buffer, ref state)) < 128)
			{
				num2 |= num << 14;
			}
			else
			{
				num2 |= (num & 0x7F) << 14;
				if ((num = ReadRawByte(ref buffer, ref state)) < 128)
				{
					num2 |= num << 21;
				}
				else
				{
					num2 |= (num & 0x7F) << 21;
					num2 |= (num = ReadRawByte(ref buffer, ref state)) << 28;
					if (num >= 128)
					{
						for (int i = 0; i < 5; i++)
						{
							if (ReadRawByte(ref buffer, ref state) < 128)
							{
								return (uint)num2;
							}
						}
						throw InvalidProtocolBufferException.MalformedVarint();
					}
				}
			}
		}
		return (uint)num2;
	}

	public static uint ParseRawLittleEndian32(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state)
	{
		if (state.bufferPos + 8 > state.bufferSize)
		{
			return ParseRawLittleEndian32SlowPath(ref buffer, ref state);
		}
		uint result = (uint)BinaryPrimitives.ReadUInt64LittleEndian(buffer.Slice(state.bufferPos, 8));
		state.bufferPos += 4;
		return result;
	}

	private static uint ParseRawLittleEndian32SlowPath(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state)
	{
		byte b = ReadRawByte(ref buffer, ref state);
		uint num = ReadRawByte(ref buffer, ref state);
		uint num2 = ReadRawByte(ref buffer, ref state);
		uint num3 = ReadRawByte(ref buffer, ref state);
		return b | (num << 8) | (num2 << 16) | (num3 << 24);
	}

	public static ulong ParseRawLittleEndian64(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state)
	{
		if (state.bufferPos + 8 > state.bufferSize)
		{
			return ParseRawLittleEndian64SlowPath(ref buffer, ref state);
		}
		ulong result = BinaryPrimitives.ReadUInt64LittleEndian(buffer.Slice(state.bufferPos, 8));
		state.bufferPos += 8;
		return result;
	}

	private static ulong ParseRawLittleEndian64SlowPath(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state)
	{
		ulong num = ReadRawByte(ref buffer, ref state);
		ulong num2 = ReadRawByte(ref buffer, ref state);
		ulong num3 = ReadRawByte(ref buffer, ref state);
		ulong num4 = ReadRawByte(ref buffer, ref state);
		ulong num5 = ReadRawByte(ref buffer, ref state);
		ulong num6 = ReadRawByte(ref buffer, ref state);
		ulong num7 = ReadRawByte(ref buffer, ref state);
		ulong num8 = ReadRawByte(ref buffer, ref state);
		return num | (num2 << 8) | (num3 << 16) | (num4 << 24) | (num5 << 32) | (num6 << 40) | (num7 << 48) | (num8 << 56);
	}

	public static double ParseDouble(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state)
	{
		if (!BitConverter.IsLittleEndian || state.bufferPos + 8 > state.bufferSize)
		{
			return BitConverter.Int64BitsToDouble((long)ParseRawLittleEndian64(ref buffer, ref state));
		}
		double result = Unsafe.ReadUnaligned<double>(ref MemoryMarshal.GetReference(buffer.Slice(state.bufferPos, 8)));
		state.bufferPos += 8;
		return result;
	}

	public static float ParseFloat(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state)
	{
		if (!BitConverter.IsLittleEndian || state.bufferPos + 4 > state.bufferSize)
		{
			return ParseFloatSlow(ref buffer, ref state);
		}
		float result = Unsafe.ReadUnaligned<float>(ref MemoryMarshal.GetReference(buffer.Slice(state.bufferPos, 4)));
		state.bufferPos += 4;
		return result;
	}

	private unsafe static float ParseFloatSlow(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state)
	{
		byte* pointer = stackalloc byte[4];
		Span<byte> span = new Span<byte>(pointer, 4);
		for (int i = 0; i < 4; i++)
		{
			span.get_Item(i) = ReadRawByte(ref buffer, ref state);
		}
		if (!BitConverter.IsLittleEndian)
		{
			span.Reverse();
		}
		return Unsafe.ReadUnaligned<float>(ref MemoryMarshal.GetReference(span));
	}

	public static byte[] ReadRawBytes(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state, int size)
	{
		if (size < 0)
		{
			throw InvalidProtocolBufferException.NegativeSize();
		}
		if (size <= state.bufferSize - state.bufferPos)
		{
			byte[] array = (byte[])(object)new Byte[size];
			buffer.Slice(state.bufferPos, size).CopyTo(array);
			state.bufferPos += size;
			return array;
		}
		return ReadRawBytesSlow(ref buffer, ref state, size);
	}

	private static byte[] ReadRawBytesSlow(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state, int size)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		ValidateCurrentLimit(ref buffer, ref state, size);
		if ((!state.segmentedBufferHelper.TotalLength.HasValue && size < buffer.Length) || IsDataAvailableInSource(ref state, size))
		{
			byte[] array = (byte[])(object)new Byte[size];
			ReadRawBytesIntoSpan(ref buffer, ref state, size, array);
			return array;
		}
		List<byte[]> val = new List<byte[]>();
		int num = state.bufferSize - state.bufferPos;
		byte[] array2 = (byte[])(object)new Byte[num];
		buffer.Slice(state.bufferPos, num).CopyTo(array2);
		val.Add(array2);
		state.bufferPos = state.bufferSize;
		int num2 = size - num;
		while (num2 > 0)
		{
			state.segmentedBufferHelper.RefillBuffer(ref buffer, ref state, mustSucceed: true);
			byte[] array3 = (byte[])(object)new Byte[Math.Min(num2, state.bufferSize)];
			buffer.Slice(0, array3.Length).CopyTo(array3);
			state.bufferPos += array3.Length;
			num2 -= array3.Length;
			val.Add(array3);
		}
		byte[] array4 = (byte[])(object)new Byte[size];
		int num3 = 0;
		Enumerator<byte[]> enumerator = val.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				byte[] current = enumerator.Current;
				Buffer.BlockCopy((Array)(object)current, 0, (Array)(object)array4, num3, current.Length);
				num3 += current.Length;
			}
			return array4;
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	public static void SkipRawBytes(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state, int size)
	{
		if (size < 0)
		{
			throw InvalidProtocolBufferException.NegativeSize();
		}
		ValidateCurrentLimit(ref buffer, ref state, size);
		if (size <= state.bufferSize - state.bufferPos)
		{
			state.bufferPos += size;
			return;
		}
		int num = state.bufferSize - state.bufferPos;
		state.bufferPos = state.bufferSize;
		state.segmentedBufferHelper.RefillBuffer(ref buffer, ref state, mustSucceed: true);
		while (size - num > state.bufferSize)
		{
			num += state.bufferSize;
			state.bufferPos = state.bufferSize;
			state.segmentedBufferHelper.RefillBuffer(ref buffer, ref state, mustSucceed: true);
		}
		state.bufferPos = size - num;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static string ReadString(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state)
	{
		int num = ParseLength(ref buffer, ref state);
		string text = ReadRawString(ref buffer, ref state, num);
		if (num * 2 <= 109)
		{
			text = String.Intern(text);
		}
		return text;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ByteString ReadBytes(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state)
	{
		int size = ParseLength(ref buffer, ref state);
		return ByteString.AttachBytes(ReadRawBytes(ref buffer, ref state, size));
	}

	[SecuritySafeCritical]
	public unsafe static string ReadRawString(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state, int length)
	{
		if (length == 0)
		{
			return String.Empty;
		}
		if (length < 0)
		{
			throw InvalidProtocolBufferException.NegativeSize();
		}
		if (length <= state.bufferSize - state.bufferPos)
		{
			string result;
			fixed (byte* reference = &MemoryMarshal.GetReference(buffer.Slice(state.bufferPos, length)))
			{
				result = WritingPrimitives.Utf8Encoding.GetString(reference, length);
			}
			state.bufferPos += length;
			return result;
		}
		return ReadStringSlow(ref buffer, ref state, length);
	}

	private unsafe static string ReadStringSlow(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state, int length)
	{
		ValidateCurrentLimit(ref buffer, ref state, length);
		if (IsDataAvailable(ref state, length))
		{
			byte[] array = null;
			Span<byte> span = ((length > 256) ? ((Span<byte>)(array = ArrayPool<byte>.Shared.Rent(length))) : stackalloc byte[length]);
			Span<byte> span2 = span;
			try
			{
				fixed (byte* reference = &MemoryMarshal.GetReference(span2))
				{
					Span<byte> byteSpan = new Span<byte>(reference, span2.Length);
					ReadRawBytesIntoSpan(ref buffer, ref state, length, byteSpan);
					return WritingPrimitives.Utf8Encoding.GetString(reference, length);
				}
			}
			finally
			{
				if (array != null)
				{
					ArrayPool<byte>.Shared.Return(array);
				}
			}
		}
		return WritingPrimitives.Utf8Encoding.GetString(ReadRawBytes(ref buffer, ref state, length), 0, length);
	}

	private static void ValidateCurrentLimit(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state, int size)
	{
		if (state.totalBytesRetired + state.bufferPos + size > state.currentLimit)
		{
			SkipRawBytes(ref buffer, ref state, state.currentLimit - state.totalBytesRetired - state.bufferPos);
			throw InvalidProtocolBufferException.TruncatedMessage();
		}
	}

	[SecuritySafeCritical]
	private static byte ReadRawByte(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state)
	{
		if (state.bufferPos == state.bufferSize)
		{
			state.segmentedBufferHelper.RefillBuffer(ref buffer, ref state, mustSucceed: true);
		}
		return buffer.get_Item(state.bufferPos++);
	}

	public static uint ReadRawVarint32(Stream input)
	{
		int num = 0;
		int i;
		for (i = 0; i < 32; i += 7)
		{
			int num2 = input.ReadByte();
			if (num2 == -1)
			{
				throw InvalidProtocolBufferException.TruncatedMessage();
			}
			num |= (num2 & 0x7F) << i;
			if ((num2 & 0x80) == 0)
			{
				return (uint)num;
			}
		}
		for (; i < 64; i += 7)
		{
			int num3 = input.ReadByte();
			if (num3 == -1)
			{
				throw InvalidProtocolBufferException.TruncatedMessage();
			}
			if ((num3 & 0x80) == 0)
			{
				return (uint)num;
			}
		}
		throw InvalidProtocolBufferException.MalformedVarint();
	}

	public static int DecodeZigZag32(uint n)
	{
		return (int)((n >> 1) ^ (0 - (n & 1)));
	}

	public static long DecodeZigZag64(ulong n)
	{
		return (long)((n >> 1) ^ (0L - (n & 1)));
	}

	public static bool IsDataAvailable(ref ParserInternalState state, int size)
	{
		if (size <= state.bufferSize - state.bufferPos)
		{
			return true;
		}
		return IsDataAvailableInSource(ref state, size);
	}

	private static bool IsDataAvailableInSource(ref ParserInternalState state, int size)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		Nullable<int> totalLength = state.segmentedBufferHelper.TotalLength;
		int totalBytesRetired = state.totalBytesRetired;
		Nullable<int> val = (totalLength.HasValue ? new Nullable<int>(totalLength.GetValueOrDefault() - totalBytesRetired) : default(Nullable<int>));
		int bufferPos = state.bufferPos;
		Nullable<int> val2 = (val.HasValue ? new Nullable<int>(val.GetValueOrDefault() - bufferPos) : default(Nullable<int>));
		return (size <= val2.GetValueOrDefault()) & val2.HasValue;
	}

	private static void ReadRawBytesIntoSpan(ref ReadOnlySpan<byte> buffer, ref ParserInternalState state, int length, Span<byte> byteSpan)
	{
		int num = length;
		while (num > 0)
		{
			if (state.bufferSize - state.bufferPos == 0)
			{
				state.segmentedBufferHelper.RefillBuffer(ref buffer, ref state, mustSucceed: true);
			}
			ReadOnlySpan<byte> readOnlySpan = buffer.Slice(state.bufferPos, Math.Min(num, state.bufferSize - state.bufferPos));
			readOnlySpan.CopyTo(byteSpan.Slice(length - num));
			num -= readOnlySpan.Length;
			state.bufferPos += readOnlySpan.Length;
		}
	}
}
